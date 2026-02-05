using SpreadsheetUtilities;

namespace FormulaTests
{
    [TestClass]
    public class FormulaTests
    {

        [TestMethod()]
        [TestCategory("1")]
        public void SimpleAddition()
        {
            Formula f = new Formula("2+2");
            Assert.AreEqual(4.0, f.Evaluate(s => 0));
        }

        [TestMethod()]
        [TestCategory("2")]
        public void SimpleSubtraction()
        {
            Formula f = new Formula("5-3");
            Assert.AreEqual(2.0, f.Evaluate(s => 0));
        }

        [TestMethod()]
        [TestCategory("3")]
        public void SimpleMultiplication()
        {
            Formula f = new Formula("5*3");
            Assert.AreEqual(15.0, f.Evaluate(s => 0));
        }

        [TestMethod()]
        [TestCategory("4")]
        public void SimpleDivision()
        {
            Formula f = new Formula("6/3");
            Assert.AreEqual(2.0, f.Evaluate(s => 0));
        }

        [TestMethod()]
        [TestCategory("5")]
        public void ComplexJustAdditionWithParentheses()
        {
            Formula f = new Formula("5 + (9 + (10 + 7))");
            Assert.AreEqual(31.0, f.Evaluate(s => 0));
        }

        [TestMethod()]
        [TestCategory("6")]
        public void ComplexJustSubtractionWithParantheses()
        {
            Formula f = new Formula("((10 - 8) - 2) - 1");
            Assert.AreEqual(-1.0, f.Evaluate(s => 0));
        }

        [TestMethod()]
        [TestCategory("7")]
        public void ComplexJustMultiplicationParentheses()
        {
            Formula f = new Formula("5 * (3 * 2) * 10");
            Assert.AreEqual(300.0, f.Evaluate(s => 0));
        }

        [TestMethod()]
        [TestCategory("8")]
        public void ComplexJustDivisionParentheses()
        {
            Formula f = new Formula("12 / (12 / 2) / 2");
            Assert.AreEqual(1.0, f.Evaluate(s => 0));
        }

        [TestMethod()]
        [TestCategory("9")]
        public void ComplexEquation_1()
        {
            Formula f = new Formula("(1 * 1) - 2 / 2");
            Assert.AreEqual(0.0, f.Evaluate(s => 0));
        }

        [TestMethod()]
        [TestCategory("10")]
        public void ComplexEquation_2()
        {
            Formula f = new Formula("2+(3+5*9)");
            Assert.AreEqual(50.0, f.Evaluate(s => 0));
        }

        [TestMethod()]
        [TestCategory("11")]
        public void ComplexEquation_3()
        {
            Formula f = new Formula("2+3*5+(3+4*8)*5+2");
            Assert.AreEqual(194.0, f.Evaluate(s => 0));
        }

        /*[TestMethod()]
        [TestCategory("12")]
        public void DivisionBy0()
        {
            Formula f = new Formula("5 / 0");
            Assert.AreEqual("A division with 0 has occurred.", f.Evaluate(s => 0));
        }

        [TestMethod()]
        [TestCategory("13")]
        public void DivisionBy0Complex()
        {
            Formula f = new Formula("(5 * 9) / 0 + 9");
            Assert.AreEqual(FormulaError("A division with 0 has occurred."), f.Evaluate(s => 0));
        }*/

        [TestMethod()]
        [TestCategory("14")]
        public void AdditionWithVarables()
        {
            Formula f = new Formula("A1 + 5 + 10");
            Assert.AreEqual(25.0, f.Evaluate(s => 10));
        }

        [TestMethod()]
        [TestCategory("15")]
        public void SubtractionWithVarables()
        {
            Formula f = new Formula("_a10 - 5 - ZED2");
            Assert.AreEqual(15.0, f.Evaluate(s => (s == "_a10") ? 40 : 20));
        }

        [TestMethod()]
        [TestCategory("16")]
        public void ComplexMultiplicationWithVarables()
        {
            Formula f = new Formula("(10 + _BZ116) * WZ112");
            Assert.AreEqual(150.0, f.Evaluate(s => (s == "WZ112") ? 5 : 20));
        }

        [TestMethod()]
        [TestCategory("17")]
        public void ComplexDivisionWithVarables()
        {
            Formula f = new Formula("_a10 / (FAKER2019 + 20)");
            Assert.AreEqual(1.0, f.Evaluate(s => (s == "_a10") ? 40 : 20));
        }

        [TestMethod()]
        [TestCategory("18")]
        public void To_StringSimpleTest()
        {
            Formula f1 = new Formula("5 + 3");
            Assert.AreEqual("5+3", f1.ToString());
        }

        [TestMethod()]
        [TestCategory("19")]
        public void To_StringManySpaces()
        {
            Formula f1 = new Formula("  5   +   3  ");
            Assert.AreEqual("5+3", f1.ToString());
        }

        [TestMethod()]
        [TestCategory("20")]
        public void To_StringVariablesManySpaces()
        {
            Formula f1 = new Formula("(x1 / y3)    +     5 * faker", s => s.ToUpper(), s => true);
            Assert.AreEqual("(X1/Y3)+5*FAKER", f1.ToString());
        }

        [TestMethod()]
        [TestCategory("21")]
        public void To_StringVariablesManySpaces_2()
        {
            Formula f1 = new Formula("(B1ggIe + _50cENt)    / 3  -  5 * Sno0pD4g", s => s.ToLower(), s => true);
            Assert.AreEqual("(b1ggie+_50cent)/3-5*sno0pd4g", f1.ToString());
        }

        [TestMethod()]
        [TestCategory("22")]
        public void Get_VariableNoNormalizer()
        {
            HashSet<string> hs = new HashSet<string>() { "_t100", "y3", "x_91", "bz156", "X_91" };
            Formula f1 = new Formula("_t100 / (y3 - x_91) + bz156 - X_91");
            Assert.IsTrue(hs.SetEquals(f1.GetVariables()));
        }

        [TestMethod()]
        [TestCategory("23")]
        public void Get_VariableWithNormalizer()
        {
            HashSet<string> hs = new HashSet<string>() { "Y15", "_A10", "X9" };
            Formula f1 = new Formula("y15 * _a10 * x9  / 5 + Y15", s => s.ToUpper(), s => true);
            Assert.IsTrue(hs.SetEquals(f1.GetVariables()));
        }

        [TestMethod()]
        [TestCategory("24")]
        public void EqualsNullFormula()
        {
            Formula f1 = new Formula("7 * 7");
            object? obj_256 = null;
            Assert.IsFalse(f1.Equals(obj_256));
        }

        [TestMethod()]
        [TestCategory("25")]
        public void EqualsCorrectValueWrongLength()
        {
            Formula f1 = new Formula("5 + 4    / 3");
            Formula f2 = new Formula("5+4 /3");

            Assert.IsTrue(f1.Equals(f2));
        }

        [TestMethod()]
        [TestCategory("26")]
        public void EqualsWrongNumber()
        {
            Formula f1 = new Formula("5 + 9    / 3");
            Formula f2 = new Formula("5+4 /3");

            Assert.IsFalse(f1.Equals(f2));
        }

        [TestMethod()]
        [TestCategory("27")]
        public void EqualsWrongOperator()
        {
            Formula f1 = new Formula("5 + 4    / 3");
            Formula f2 = new Formula("5+4 -3");

            Assert.IsFalse(f1.Equals(f2));
        }

        [TestMethod()]
        [TestCategory("25")]
        public void EqualsWrongVariable()
        {
            Formula f1 = new Formula("5 + a_78    / 3");
            Formula f2 = new Formula("5+x10 /3");

            Assert.IsFalse(f1.Equals(f2));
        }

        [TestMethod()]
        [TestCategory("26")]
        public void EqualsWrongVariables()
        {
            Formula f1 = new Formula("_u75 + 4    / t_5000");
            Formula f2 = new Formula("_u75+4 /t_5000");

            Assert.IsTrue(f1.Equals(f2));
        }

        [TestMethod()]
        [TestCategory("27")]
        public void EqualsWrongLength()
        {
            Formula f1 = new Formula("_u75 + 4    / t_5000 - 33");
            Formula f2 = new Formula("_u75+4 /t_5000");

            Assert.IsFalse(f1.Equals(f2));
        }

        [TestMethod()]
        [TestCategory("28")]
        public void DoubleEqualOperatorTest()
        {
            Formula f1 = new Formula("x6 + 10 /    33");
            Formula f2 = new Formula("x6 + 10/33");

            Assert.IsTrue(f1 == f2);
        }

        [TestMethod()]
        [TestCategory("29")]
        public void DoubleEqualComplexOperatorTest()
        {
            Formula f1 = new Formula("X6 + (10 * _a100) /    33 - 89");
            Formula f2 = new Formula("x6 + (10*_A100) /33 - 89");

            Assert.IsTrue(f1 == f2);
        }

        [TestMethod()]
        [TestCategory("30")]
        public void GetHashCodeTest()
        {
            Formula f1 = new Formula("(((go5 + 3) / y15) -     6)");
            Formula f2 = new Formula("(((gO5 +     3) / Y15) -6)");

            Assert.IsTrue(f1 == f2);
        }

        [TestMethod()]
        [TestCategory("31")]
        public void NotEqualSymbolTest()
        {
            Formula f1 = new Formula("(((go5 + 3) / y15) -     6)");
            Formula f2 = new Formula("(((gO5 +     3) / Y15) -6)");

            Assert.IsFalse(f1 != f2);
        }

        [TestMethod()]
        [TestCategory("32")]
        public void NotEqualSymbolTest_2()
        {
            Formula f1 = new Formula("(((go5 + 3) - y15) - 6)");
            Formula f2 = new Formula("(((gO5 + 45) / Y15) - 6)");

            Assert.IsTrue(f1 != f2);
        }


        [TestMethod()]
        public void Rule_1Test() 
        {
            Formula f1 = new Formula("(2 + 3)");

            Assert.ThrowsException<FormulaFormatException>(() => new Formula("(4 + 3) / 1A + 9 * (10 - 3)"));
            Assert.ThrowsException<FormulaFormatException>(() => new Formula("($ + 3) / 9 + 9 * (10 - 3)"));
        }

        [TestMethod()]
        public void Rule_2Test()
        {
            Formula f1 = new Formula("5 + 3");

            Assert.ThrowsException<FormulaFormatException>(() => new Formula(""));
        }

        [TestMethod()]
        public void Rule_3Test()
        {
            Formula f1 = new Formula("(((((5 - 2) + 10) * 3) / 4 + 5))");

            Assert.ThrowsException<FormulaFormatException>(() => new Formula("4 + ((5 - 3) - 4)) * 3"));
            Assert.ThrowsException<FormulaFormatException>(() => new Formula("((3 + 4) * 2) - 5) + 10)"));
            Assert.ThrowsException<FormulaFormatException>(() => new Formula("3 * 4 + (5 - 2))"));
        }

        [TestMethod()]
        public void Rule_4Test()
        {
            Formula f1 = new Formula("5 * (6 / ( 2 +((5 + 1)) - 9))");

            Assert.ThrowsException<FormulaFormatException>(() => new Formula("6 / (5 * (((4 + 10))"));
            Assert.ThrowsException<FormulaFormatException>(() => new Formula("((5 + 5) / 5"));
            Assert.ThrowsException<FormulaFormatException>(() => new Formula("6 + (10 * (5 / 5) + 5"));
        }

        [TestMethod()]
        public void Rule_5Test()
        {
            Formula f1 = new Formula("5 * (6 + 7)");
            Formula f2 = new Formula("_2 / 4 / (4 + 5)");

            Assert.ThrowsException<FormulaFormatException>(() => new Formula("-5 + 6 / 8"));
            Assert.ThrowsException<FormulaFormatException>(() => new Formula(") / 5 + 10"));
        }
            
        [TestMethod()]
        public void Rule_6Test()
        {
            Formula f1 = new Formula("5 + 3");
            Formula f2 = new Formula("5 * (10 + 6)");
            Formula f3 = new Formula("4 / 4 * AA22");

            Assert.ThrowsException<FormulaFormatException>(() => new Formula("5 + 6 * 3 -"));
            Assert.ThrowsException<FormulaFormatException>(() => new Formula("(7 + 5) / 10("));
        }

        [TestMethod()]
        public void Rule_7Test()
        {
            Assert.ThrowsException<FormulaFormatException>(() => new Formula("( + 3) / 5"));
            Assert.ThrowsException<FormulaFormatException>(() => new Formula("5 + 3 / ()"));
            Assert.ThrowsException<FormulaFormatException>(() => new Formula("7 / )"));
            Assert.ThrowsException<FormulaFormatException>(() => new Formula("6 + +"));
        }

        [TestMethod()]
        public void Rule_8Test()
        {
            Assert.ThrowsException<FormulaFormatException>(() => new Formula("(5 + 6 6)"));
            Assert.ThrowsException<FormulaFormatException>(() => new Formula("5 * 8 ("));
            Assert.ThrowsException<FormulaFormatException>(() => new Formula("7 + G44 T_23"));

            Assert.ThrowsException<FormulaFormatException>(() => new Formula("4 * EE22 ("));
            Assert.ThrowsException<FormulaFormatException>(() => new Formula("_23 6"));
            Assert.ThrowsException<FormulaFormatException>(() => new Formula("_t ("));
        }
    }
}