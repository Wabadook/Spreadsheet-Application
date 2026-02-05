using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace FormulaEvaluator
{
    public static class Evaluator
    {
        /// <summary>
        /// A delegate dedicated to locate a varible in a spreadsheet and return the 
        /// numerical value that variable holds.
        /// </summary>
        /// <param name="v">The varible that whole a numeric value.</param>
        /// <returns>An integer value that the variable v hold.</returns>
        public delegate int Lookup(String v);

        /// <summary>
        /// Takes an equation exp as a string, break it down into an array consists of each elements of exp as strings. Process
        /// the equation and return the result as an integer. 
        /// </summary>
        /// <param name="exp">A mathematical equation that need to be solved.</param>
        /// <param name="variableEvaluator">Delegate use to look up the value of a cell.</param>
        /// <returns>The result of the provided equation as an integer.</returns>
        public static int Evaluate(String exp, Lookup variableEvaluator)
        {
            Stack <int> value = new Stack <int>();
            Stack <string> operators = new Stack <string>();

            int t;
            int topValue;
            int bottomValue;
            string op;

            string[] substrings = Regex.Split(exp, "(\\()|(\\))|(-)|(\\+)|(\\*)|(/)");

            //Loop through the array of elements within the equation.
            for (int i = 0; i < substrings.Length; i++)
            {
                //If the substring is whitespace, skip one loop...
                if (string.IsNullOrEmpty((string?)substrings.GetValue(i))) { continue; }

                //1st Condition: Integer. 
                //Check if the substring can be outputed as an int.
                if (int.TryParse(substrings[i], out t)) 
                {
                    
                    //Safeguard for case: operator.Count() == 0.
                    if (operators.Count() != 0)
                    {
                        //If peeked operators are either "*" or "/", proceed...
                        if (operators.Peek() == "*" || operators.Peek() == "/")
                        {
                            topValue = value.Pop();
                            op = operators.Pop();

                            //Check for division with 0 here.
                            if (op == "/" && t == 0)
                            {
                                throw new ArgumentException("A division with 0 has occurred.");
                            }

                            value.Push(Operate(topValue, t, op));
                        }
                        else
                        {
                            value.Push(t);
                        }
                    }

                    //This else clause is dedicated for situation where the stack is empty (First iteration).
                    else
                    {
                        value.Push(t);
                    }
                }

                //2nd Condition: Variables.
                //If the substring is string with a word, proceed...
                else if (Regex.IsMatch(substrings[i], "[a-zA-Z]")) 
                {
                    //Check if variable is legal (a word followed by a number)...
                    if (!Regex.IsMatch(substrings[i], "^[a-zA-Z][0-9]$")) 
                    {
                        throw new ArgumentException("This is not a valid variable.");
                    }

                    //Use delegate to determine value of t. 
                    t = variableEvaluator(substrings[i].Trim());

                    //Safeguard for case: operator.Count() == 0.   
                    if (operators.Count() != 0)
                    {
                        //If peeked operators are either "*" or "/", proceed...
                        if (operators.Peek() == "*" || operators.Peek() == "/")
                        {
                            topValue = value.Pop();
                            op = operators.Pop();

                            //Check for division with 0 here.
                            if (op == "/" && t == 0)
                            {
                                throw new ArgumentException("A division with 0 has occurred.");
                            }

                            value.Push(Operate(topValue, t, op));
                        }
                        else
                        {
                            value.Push(t);
                        }
                    }

                    //This "else" clause is dedicated for situation where the stack is empty (First iteration).
                    else
                    {
                        value.Push(t);
                    }
                } 

                //3rd Condition: + or -.
                //Check if substring is either "+" or "-"
                else if (substrings[i] == "+" || substrings[i] == "-")
                {

                    //Safeguard for case: operator.Count() == 0. 
                    if (operators.Count != 0)
                    {
                        //If the the operators on top of the stack is either + or -, proceed...
                        if (operators.Peek() == "+" || operators.Peek() == "-")
                        {
                            //If value stack contains less than 2 values -> Don't pop, throw exception.
                            if (value.Count() < 2)
                            {
                                throw new Exception("There are not enough values to operate on (Less than 2).");
                            }

                            bottomValue = value.Pop();
                            topValue = value.Pop();
                            op = operators.Pop();

                            value.Push(Operate(topValue, bottomValue, op));
                        }
                    }

                    //Push operator onto operator stack.
                    operators.Push(substrings[i]);      //Need to take a look at this later...
                } 

                //4th Condition: * or /.
                //If substring is either "*" or "/", push it onto operators stack.
                else if (substrings[i] == "*" || substrings[i] == "/")
                {
                    operators.Push(substrings[i]);
                }

                //5th Condition: (.
                //If substring is "(", push it onto operators stack.
                else if (substrings[i] == "(") 
                {
                    operators.Push(substrings[i]);
                }

                //6th Condition: ). 
                //If substring is "}", proceed and calculate accordingly depeneding on the content within the brackets.
                else if (substrings[i] == ")") 
                {

                    //Safeguard for case: operator.Count() == 0.
                    if (operators.Count() != 0)
                    {
                        if (operators.Peek() == "+" || operators.Peek() == "-")
                        {
                            bottomValue = value.Pop();
                            topValue = value.Pop();
                            op = operators.Pop();

                            value.Push(Operate(topValue, bottomValue, op));

                            //There are still operator -> Peak to check if it's "("
                            if (operators.Count() != 0)
                            {
                                //Check for unexpected "(" here.
                                if (operators.Peek() != "(")
                                {
                                    throw new ArgumentException("There exist no opening bracket for this closing bracket.");
                                }
                            }
                            //If operator stack is empty -> Throw exception.
                            else
                            {
                                throw new ArgumentException("The equation is invalid.");
                            }
                          
                            //operators.Pop();                   //Pop the "(" token if the condtion above passes.
                        }
                    }

                    operators.Pop();

                    //Safeguard for case: operator.Count() == 0.
                    if (operators.Count() != 0)
                    {
                        if (operators.Peek() == "*" || operators.Peek() == "/")
                        {
                            //If value stack contains less than 2 values -> Don't pop, throw exception.
                            if (value.Count() < 2)
                            {
                                throw new Exception("There are not enough values to operate on (Less than 2).");
                            }

                            bottomValue = value.Pop();
                            topValue = value.Pop();
                            op = operators.Pop();

                            //Check for division with 0 here.
                            if (op == "/" && bottomValue == 0)
                            {
                                throw new ArgumentException("A division with 0 has occurred.");
                            }

                            value.Push(Operate(topValue, bottomValue, op));
                        }
                    }
                }
            }    

            //Check if operators stack is empty.
            //Operator stack is empty -> Value stack has 1 value.
            if (operators.Count() == 0) 
            {
                //Safeguard for case: value.Count() != 1.
                if (value.Count() != 1)
                {
                    throw new ArgumentException("The equation is invalid");
                }

                return value.Pop();
            }
           
            //Check if operator is not empty.
            if (operators.Count() != 0)
            {
                //If value stack doesn't have 2 values left, throw exception.
                if (value.Count() != 2)
                {
                    throw new ArgumentException("There are not enough value left to be operate on.");
                }

                bottomValue = value.Pop();
                topValue = value.Pop();
                op = operators.Pop();

                return Operate(topValue, bottomValue, op);  
            }
            
            return value.Pop();
        }

        /// <summary>
        /// Calculate and return an int depending on the given values and operator.
        /// </summary>
        /// <param name="topValue">Integer value that will be the operant.</param>
        /// <param name="bottomValue">Integer value that will be operated on.</param>
        /// <param name="operatorUsed">The desired operator to apply to the two sent in values.</param>
        /// <returns>The result of the equation.</returns>
        private static int Operate(int topValue, int bottomValue, string operatorUsed)
        {
            if (operatorUsed == "*")
            {
                return topValue * bottomValue;
            }
            else if (operatorUsed == "/")
            {
                return topValue / bottomValue;
            }
            else if (operatorUsed == "+")
            {
                return (topValue + bottomValue);
            }
            else
            {
                return topValue - bottomValue;
            }
        }
    }
}