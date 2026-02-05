// Skeleton written by Profs Zachary, Kopta and Martin for CS 3500
// Read the entire skeleton carefully and completely before you
// do anything else!
// Last updated: August 2023 (small tweak to API)

using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace SpreadsheetUtilities;

/// <summary>
/// Represents formulas written in standard infix notation using standard precedence
/// rules.  The allowed symbols are non-negative numbers written using double-precision
/// floating-point syntax (without unary preceeding '-' or '+');
/// variables that consist of a letter or underscore followed by
/// zero or more letters, underscores, or digits; parentheses; and the four operator
/// symbols +, -, *, and /.
///
/// Spaces are significant only insofar that they delimit tokens.  For example, "xy" is
/// a single variable, "x y" consists of two variables "x" and y; "x23" is a single variable;
/// and "x 23" consists of a variable "x" and a number "23".
///
/// Associated with every formula are two delegates: a normalizer and a validator.  The
/// normalizer is used to convert variables into a canonical form. The validator is used to
/// add extra restrictions on the validity of a variable, beyond the base condition that
/// variables must always be legal: they must consist of a letter or underscore followed
/// by zero or more letters, underscores, or digits.
/// Their use is described in detail in the constructor and method comments.
/// </summary>
public class Formula
{
    private string formula;
    private Func<string, bool> isValid;
    private string[] substrings; 

    /// <summary>
    /// Creates a Formula from a string that consists of an infix expression written as
    /// described in the class comment.  If the expression is syntactically invalid,
    /// throws a FormulaFormatException with an explanatory Message.
    ///
    /// The associated normalizer is the identity function, and the associated validator
    /// maps every string to true.
    /// </summary>
    public Formula(string formula) :
        this(formula, s => s, s => true)
    {
    }

    /// <summary>
    /// Creates a Formula from a string that consists of an infix expression written as
    /// described in the class comment.  If the expression is syntactically incorrect,
    /// throws a FormulaFormatException with an explanatory Message.
    ///
    /// The associated normalizer and validator are the second and third parameters,
    /// respectively.
    ///
    /// If the formula contains a variable v such that normalize(v) is not a legal variable,
    /// throws a FormulaFormatException with an explanatory message.
    ///
    /// If the formula contains a variable v such that isValid(normalize(v)) is false,
    /// throws a FormulaFormatException with an explanatory message.
    ///
    /// Suppose that N is a method that converts all the letters in a string to upper case, and
    /// that V is a method that returns true only if a string consists of one letter followed
    /// by one digit.  Then:
    ///
    /// new Formula("x2+y3", N, V) should succeed
    /// new Formula("x+y3", N, V) should throw an exception, since V(N("x")) is false
    /// new Formula("2x+y3", N, V) should throw an exception, since "2x+y3" is syntactically incorrect.
    /// </summary>
    public Formula(string formula, Func<string, string> normalize, Func<string, bool> isValid)
    {
        //Get rid of the warning.
        this.formula = formula;

        //Save them to use later in other methods.
        this.isValid = isValid;

        //Opening and closing parentheses counters.
        int oParentNum = 0;
        int cParentNum = 0;

        string firstToken;
        string lastToken;

        //Put all the tokens into an array to be evaluate.
        string[] substrings = GetTokens(normalize(formula)).ToArray();
        this.substrings = substrings;

        //Check if first/last token is Null. 
        //2. One Token.
        try
        {
            firstToken = substrings[0];
            lastToken = substrings[substrings.Length - 1];
        }
        catch (Exception)                                                        
        {
            throw new FormulaFormatException("The formula must be at least 1 token long.");
        }

        //Loop through "substrings" to find any SYNTACTICAL error(s)...
        for (int i = 0; i < substrings.Length; i++) 
        {
            //Count the amount of (
            if (substrings[i].Equals("(")) oParentNum += 1;
            if (substrings[i].Equals(")")) cParentNum += 1;

            //1. Parsing
            //Check if the current token is not an operator, or not a number (int or double), or not a variable.
            if (!IsOperator(substrings[i]) && !IsNumber(substrings[i]) && !IsValidandLegal(substrings[i], isValid))
            {
                throw new FormulaFormatException("The token is not valid.");
            }

            //3. Right Parentheses (???)
            //Check if current # of closing parentheses are higher than the current # of opening parentheses.
            else if (cParentNum > oParentNum)
            {
                throw new FormulaFormatException("There are more closing parentheses than opening parentheses.");
            }

            //4. Balanced Parentheses (???)
            //Check if the current # of closing parentheses is equal to the current # of opening parentheses.
            else if (i == substrings.Count() - 1 && oParentNum != cParentNum)
            {
                throw new FormulaFormatException("The amount of opening and closing parentheses doesn't line up.");
            }

            //5. Starting Token Rule
            //Check if the first token of the equation is not (, or not a number (int or double), or not a variable.
            else if (!firstToken.Equals("(") && !IsNumber(firstToken) && !IsValidandLegal(firstToken, isValid))
            {
                throw new FormulaFormatException("The first token is invalid.");
            }

            //6. Ending Token Rule
            //Check if the last token of the equation is not a ), or not a number (int or double), or not a variable.
            else if (!lastToken.Equals(")") && !IsNumber(lastToken) && !IsValidandLegal(lastToken, isValid))
            {
                throw new FormulaFormatException("The last token is invalid.");
            }

            //7. Parenthesis/Operator Following 
            //Check if the current token is a (, or an operator.
            else if (substrings[i].Equals("(") || IsOperator(substrings[i]) && !substrings[i].Equals(")"))
            {
                string nextToken;

                //Check if there exist another token.
                if (i + 1 < substrings.Length)
                {
                    //Check the next token in the array. 
                    //If the next position in the array is empty, the formula is invalid by default.
                    try
                    {
                        nextToken = substrings[i + 1];
                    }
                    catch (Exception)
                    {
                        throw new FormulaFormatException("The formula is invalid (no value after operator).");
                    }

                    //Check if the next token is not a number (int or decimal), or not a (, or not a variable.
                    if (!IsNumber(nextToken) && !nextToken.Equals("(") && !IsValidandLegal(nextToken,isValid))
                    {
                        throw new FormulaFormatException("The formula is invalid (no value after operator).");
                    }
                }
            }

            //8. Extra Following
            //Check if the current token is a ), or a variable, or is a number (int or decimal).
            else if (substrings[i].Equals(")") || isValid(substrings[i]) || IsNumber(substrings[i]))
            {
                //Check if there exist another token.
                if (i + 1 < substrings.Length)
                {
                    //Check if the next token is not a ), or not an operator -> throw.
                    if (!substrings[i + 1].Equals(")") && !IsOperator(substrings[i + 1])) {
                        throw new FormulaFormatException("The formula is invalid.");
                    }
                }

            }
        }
    }

    /// <summary>
    /// Evaluates this Formula, using the lookup delegate to determine the values of
    /// variables.  When a variable symbol v needs to be determined, it should be looked up
    /// via lookup(normalize(v)). (Here, normalize is the normalizer that was passed to
    /// the constructor.)
    ///
    /// For example, if L("x") is 2, L("X") is 4, and N is a method that converts all the letters
    /// in a string to upper case:
    ///
    /// new Formula("x+7", N, s => true).Evaluate(L) is 11
    /// new Formula("x+7").Evaluate(L) is 9
    ///
    /// Given a variable symbol as its parameter, lookup returns the variable's value
    /// (if it has one) or throws an ArgumentException (otherwise).
    ///
    /// If no undefined variables or divisions by zero are encountered when evaluating
    /// this Formula, the value is returned.  Otherwise, a FormulaError is returned.
    /// The Reason property of the FormulaError should have a meaningful explanation.
    ///
    /// This method should never throw an exception.
    /// </summary>
    public object Evaluate(Func<string, double> lookup)
    {
        //Delegate should be in charge of throwing Exception for unknown variable(s).
        //Illegal Formulae won't be able to make it into this loop due to safeguards in Constructor.

        Stack<double> value = new Stack<double>();
        Stack<string> operators = new Stack<string>();

        double t;
        double topValue;
        double bottomValue;
        string op;

        //Loop through the array of elements within the equation.
        for (int i = 0; i < substrings.Length; i++)
        {
            //1st Condition: Double. 
            //Check if the substring can be outputed as a double.
            if (double.TryParse(substrings[i], out t))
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
                            return new FormulaError("A division with 0 has occurred.");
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
            else if (Regex.IsMatch(substrings[i], @"^[a-zA-Z_][a-zA-Z0-9_]*$"))
            {

                //Use delegate to determine value of t. If delegate can't find variable value, then return Formula Error.
                try 
                {
                    t = lookup(substrings[i]);
                } catch (Exception)
                {
                    return new FormulaError("Unknown variable.");
                }

                //Check if variables that about to be used for mathematics purpose is not of type double.
                if (!t.GetType().Equals(typeof(double)))
                {
                    return new FormulaError("The variable doesn't contains a double value.");
                }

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
                            return new FormulaError("A division with 0 has occurred.");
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
                            return new FormulaError("There are not enough values to operate on (Less than 2).");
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
                        //If value stack contains less than 2 values -> Don't pop, throw exception.
                        if (value.Count() < 2)
                        {
                            return new FormulaError("There are not enough values to operate on (Less than 2).");
                        }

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
                                return new FormulaError("There exist no opening bracket for this closing bracket.");
                            }
                        }
                        //If operator stack is empty -> Throw exception.
                        else
                        {
                            return new FormulaError("The equation is invalid.");
                        }

                    }
                }

                operators.Pop();                   //Pop the "(" token if the condtion above passes.

                //Safeguard for case: operator.Count() == 0.
                if (operators.Count() != 0)
                {
                    if (operators.Peek() == "*" || operators.Peek() == "/")
                    {
                        bottomValue = value.Pop();
                        topValue = value.Pop();
                        op = operators.Pop();

                        //Check for division with 0 here.
                        if (op == "/" && bottomValue == 0)
                        {
                            return new FormulaError("A division with 0 has occurred.");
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
    /// Enumerates the normalized versions of all of the variables that occur in this
    /// formula.  No normalization may appear more than once in the enumeration, even
    /// if it appears more than once in this Formula.
    ///
    /// For example, if N is a method that converts all the letters in a string to upper case:
    ///
    /// new Formula("x+y*z", N, s => true).GetVariables() should enumerate "X", "Y", and "Z"
    /// new Formula("x+X*z", N, s => true).GetVariables() should enumerate "X" and "Z".
    /// new Formula("x+X*z").GetVariables() should enumerate "x", "X", and "z".
    /// </summary>
    public IEnumerable<string> GetVariables()
    {
        HashSet<string> variables = new HashSet<string>();

        foreach (string s in substrings)
        {
            if (IsValidandLegal(s, isValid))
            {
                variables.Add(s);
            }
        }

        return variables;
    }

    /// <summary>
    /// Returns a string containing no spaces which, if passed to the Formula
    /// constructor, will produce a Formula f such that this.Equals(f).  All of the
    /// variables in the string should be normalized.
    ///
    /// For example, if N is a method that converts all the letters in a string to upper case:
    ///
    /// new Formula("x + y", N, s => true).ToString() should return "X+Y"
    /// new Formula("x + Y").ToString() should return "x+Y"
    /// </summary>
    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        foreach (string s in substrings)
        {
            sb.Append(s);
        }

        return sb.ToString();        
    }

    /// <summary>
    /// If obj is null or obj is not a Formula, returns false.  Otherwise, reports
    /// whether or not this Formula and obj are equal.
    ///
    /// Two Formulas are considered equal if they consist of the same tokens in the
    /// same order.  To determine token equality, all tokens are compared as strings
    /// except for numeric tokens and variable tokens.
    /// Numeric tokens are considered equal if they are equal after being "normalized" by
    /// using C#'s standard conversion from string to double (and optionally back to a string).
    /// Variable tokens are considered equal if their normalized forms are equal, as
    /// defined by the provided normalizer.
    ///
    /// For example, if N is a method that converts all the letters in a string to upper case:
    ///
    /// new Formula("x1+y2", N, s => true).Equals(new Formula("X1  +  Y2")) is true
    /// new Formula("x1+y2").Equals(new Formula("X1+Y2")) is false
    /// new Formula("x1+y2").Equals(new Formula("y2+x1")) is false
    /// new Formula("2.0 + x7").Equals(new Formula("2.000 + x7")) is true
    /// </summary>
    public override bool Equals(object? obj)
    {
        //If object is null -> return false;
        if (obj == null)                       
        {
            return false;
        }

        try
        {
            Formula testFormula = (Formula)obj;
        }
        catch (Exception) 
        {
            return false;
        }

        //Create a new formula with the given obj to compare to the original Formula.
        //If the obj is not a valid formula, Formula Constructor should throw.
        Formula compareFormula = (Formula)obj;

        //Check the length first. If length differs -> !Equals. If this loop (and inner-loop(s) go through) -> Return true.
        if (!substrings.Length.Equals(compareFormula.substrings.Length))
        {
            return false;
        }
        //Check for any fails. Only return false. If this loop goes through, return true.
        else
        {
            for (int i = 0; i < substrings.Length; i++)
            {
                //Check if elements at index i are operators.
                if (IsOperator(substrings[i]) && IsOperator(compareFormula.substrings[i]))
                {
                    //If the operators aren't equal -> return false.
                    if (!substrings[i].Equals(compareFormula.substrings[i]))
                    {
                        return false;
                    }
                }
                //Check if elements at index i are numbers.
                else if (IsNumber(substrings[i]) && IsNumber(substrings[i]))
                {
                    double.TryParse(substrings[i], out double substringValue);
                    double.TryParse(compareFormula.substrings[i], out double compareSubstringValue);

                    if (!substringValue.Equals(compareSubstringValue))
                    {
                        return false;
                    }
                }
                //Check if the elements at index i are valid and legal variables.
                else if (IsValidandLegal(substrings[i], isValid) && IsValidandLegal(compareFormula.substrings[i], compareFormula.isValid))
                {
                    string substringVar = substrings[i];
                    string compareFormulaSubstringVar = compareFormula.substrings[i];

                    if (!substringVar.Equals(compareFormulaSubstringVar))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    /// <summary>
    /// Reports whether f1 == f2, using the notion of equality from the Equals method.
    /// Note that f1 and f2 cannot be null, because their types are non-nullable
    /// </summary>
    public static bool operator ==(Formula f1, Formula f2)
    {
        return f1.Equals(f2);
    }

    /// <summary>
    /// Reports whether f1 != f2, using the notion of equality from the Equals method.
    /// Note that f1 and f2 cannot be null, because their types are non-nullable
    /// </summary>
    public static bool operator !=(Formula f1, Formula f2)
    {
        return !f1.Equals(f2);
    }

    /// <summary>
    /// Returns a hash code for this Formula.  If f1.Equals(f2), then it must be the
    /// case that f1.GetHashCode() == f2.GetHashCode().  Ideally, the probability that two
    /// randomly-generated unequal Formulae have the same hash code should be extremely small.
    /// </summary>
    public override int GetHashCode()
    {
        int hashCode = 0;

        foreach (string s in substrings)
        {
            hashCode += Encoding.ASCII.GetByteCount(s);
        }
        return hashCode;
    }

    /// <summary>
    /// Given an expression, enumerates the tokens that compose it.  Tokens are left paren;
    /// right paren; one of the four operator symbols; a legal variable token;
    /// a double literal; and anything that doesn't match one of those patterns.
    /// There are no empty tokens, and no token contains white space.
    /// </summary>
    /// DON'T TOUCH THIS!
    private static IEnumerable<string> GetTokens(string formula)
    {
        // Patterns for individual tokens
        string lpPattern = @"\(";
        string rpPattern = @"\)";
        string opPattern = @"[\+\-*/]";
        string varPattern = @"[a-zA-Z_](?: [a-zA-Z_]|\d)*";
        string doublePattern = @"(?: \d+\.\d* | \d*\.\d+ | \d+ ) (?: [eE][\+-]?\d+)?";
        string spacePattern = @"\s+";

        // Overall pattern
        string pattern = string.Format("({0}) | ({1}) | ({2}) | ({3}) | ({4}) | ({5})",
                                        lpPattern, rpPattern, opPattern, varPattern, doublePattern, spacePattern);

        // Enumerate matching tokens that don't consist solely of white space.
        foreach (string s in Regex.Split(formula, pattern, RegexOptions.IgnorePatternWhitespace))
        {
            if (!Regex.IsMatch(s, @"^\s*$", RegexOptions.Singleline))
            {
                yield return s;
            }
        }
    }


///--------------------------------------------------SELF-IMPLEMENTED PRIVATE METHODS--------------------------------------------------///

    /// <summary>
    /// Check if the current token being sent in is a valid double (Should also cover scientific notion).
    /// </summary>
    /// <param name="s">The token in question.</param>
    /// <returns>Confirmation if the token is a valid value.</returns>
    /// 
    private static bool IsNumber(string s)
    {
        double value;

        if (double.TryParse(s, out value))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Check if the current token being sent in is a valid operator.
    /// </summary>
    /// <param name="s">The token in question</param>
    /// <returns>Confirmation if the token is a valid operator</returns>
    private static bool IsOperator(string s)
    {
        switch(s)
        {
            case "(":
                return true;
            case ")":
                return true;
            case "+":
                return true;
            case "-":
                return true;
            case "*":
                return true;
            case "/":
                return true;
        }

        return false;
    }

    /// <summary>
    /// Calculate and return an int depending on the given values and operator.
    /// </summary>
    /// <param name="topValue">Integer value that will be the operant.</param>
    /// <param name="bottomValue">Integer value that will be operated on.</param>
    /// <param name="operatorUsed">The desired operator to apply to the two sent in values.</param>
    /// <returns>The result of the equation.</returns>
    private static double Operate(double topValue, double bottomValue, string operatorUsed)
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

    /// <summary>
    /// Check if the sent in variable is valid (according to user's restriction) and legal (according to requirments)
    /// </summary>
    /// <param name="s">The varaible in question.</param>
    /// <param name="isValid">The delegate provided by the user to limit variable name restriction.</param>
    /// <returns>Indication for if the variable is valid and legal.</returns>
    private static bool IsValidandLegal (string s, Func<string, bool> isValid)
    {
        if (Regex.IsMatch(s, @"^[a-zA-Z_][a-zA-Z0-9_]*$"))
        {
            if (isValid(s))
            {
                return true;
            }
        }

        return false;
    }
}

///--------------------------------------------------DO NOT TOUCH THESE!--------------------------------------------------///

/// <summary>
/// Used to report syntactic errors in the argument to the Formula constructor.
/// </summary>
public class FormulaFormatException : Exception
{
    /// <summary>
    /// Constructs a FormulaFormatException containing the explanatory message.
    /// </summary>
    public FormulaFormatException(string message) : base(message)
    {
    }
}

/// <summary>
/// Used as a possible return value of the Formula.Evaluate method.
/// </summary>
public struct FormulaError
{
    /// <summary>
    /// Constructs a FormulaError containing the explanatory reason.
    /// </summary>
    /// <param name="reason"></param>
    public FormulaError(string reason) : this()
    {
        Reason = reason;
    }

    /// <summary>
    ///  The reason why this FormulaError was created.
    /// </summary>
    public string Reason { get; private set; }
}