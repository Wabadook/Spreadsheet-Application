using FormulaEvaluator;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace DLL_Testing
{
    internal class Program
    {

        /// <summary>
        /// Searcher function based on Jaibir Sandhu's tests.  
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        static int Calculate(string s)
        {
            if (s == "A1")
                return 7;

            throw new Exception("It's not a cell.");
        }

        static void Main(string[] args)
        {

            //Succesfull Tests
            //string formula = "6 / (3 * (4 - 3))";  //Answer: 2
            //string formula = "6 + 5";              //Answer: 11
            //string formula = "6 * 5";              //Answer: 30
            //string formula = "6 - 5";              //Answer: 1
            //string formula = "6 / 3";              //Answer: 2
            //string formula = "(5 + 6) / 11";       //Answer: 1
            //string formula = "10 + (2 + 3) * 2";   //Answer: 20
            //string formula = "10 + 5 / (2 + 3)";   //Answer: 11
            string formula = "A1 + A1";            //Answer: 14

            //Error-bounded Tests
            //string formula = "4 / (9 - 9)";
            //string formula = "--5";

            string[] substrings = Regex.Split(formula, "(\\()|(\\))|(-)|(\\+)|(\\*)|(/)");

            Console.WriteLine(Evaluator.Evaluate(formula,Calculate));

        }
    }
}