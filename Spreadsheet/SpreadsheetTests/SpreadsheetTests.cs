using SpreadsheetUtilities;
using SS;
using System.Linq;
using System.Text.Json;

namespace SpreadsheetTests
{
    [TestClass]
    public class SpreadsheetTests
    {
        //---------------------------------------------GetNamesOfAllNonemptyCells Tests---------------------------------------------//
        [TestMethod]
        [TestCategory("1")]
        public void GetNamesOfAllNonemptyCells_NonEmpty()
        {
            Spreadsheet ss = new Spreadsheet();
            List<string> answer = new List<string>() { "A1", "A2", "A3" };

            ss.SetContentsOfCell("A1", "45");
            ss.SetContentsOfCell("A2", "56");
            ss.SetContentsOfCell("A3", "71");

            Assert.IsTrue(ss.GetNamesOfAllNonemptyCells().SequenceEqual(answer));
        }

        [TestMethod]
        [TestCategory("2")]
        public void GetNamesOfAllNonemptyCells_Empty()
        {
            Spreadsheet ss = new Spreadsheet();
            HashSet<string> answer = new HashSet<string>() { };

            Assert.IsTrue(ss.GetNamesOfAllNonemptyCells().SequenceEqual(answer));
        }

        [TestMethod]
        [TestCategory("3")]
        public void GetCellContents_InvalidNameJustNumbers()
        {
            Spreadsheet ss = new Spreadsheet();

            Assert.ThrowsException<InvalidNameException>(() => ss.GetCellContents("12"));
        }

        //---------------------------------------------GetCellContents Tests---------------------------------------------//
        [TestMethod]
        [TestCategory("4")]
        public void GetCellContents_InvalidNameNumbersAndWords()
        {
            Spreadsheet ss = new Spreadsheet();

            Assert.ThrowsException<InvalidNameException>(() => ss.GetCellContents("34A"));
        }

        [TestMethod]
        [TestCategory("5")]
        public void GetCellContents_InvalidCharacter()
        {
            Spreadsheet ss = new Spreadsheet();

            Assert.ThrowsException<InvalidNameException>(() => ss.GetCellContents("&"));
        }

        [TestMethod]
        [TestCategory("6")]
        public void GetCellContents_VariableCell()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("_t1", "_t3");

            Assert.IsInstanceOfType(ss.GetCellContents("_t1"), typeof(string));
        }

        [TestMethod]
        [TestCategory("7")]
        public void GetCellContents_NumberCell()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("Z_56", "67");

            Assert.IsInstanceOfType(ss.GetCellContents("Z_56"), typeof(double));
        }

        [TestMethod]
        [TestCategory("8")]
        public void GetCellContents_FormulaCell()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("_23", "=(A56 + 17) / 3");

            Assert.IsInstanceOfType(ss.GetCellContents("_23"), typeof(Formula));
        }

        //---------------------------------------------SetCellContents Tests---------------------------------------------//
        [TestMethod]
        [TestCategory("9")]
        public void SetCellContents_InvalidName()
        {
            Spreadsheet ss = new Spreadsheet();

            Assert.ThrowsException<InvalidNameException>(() => ss.SetContentsOfCell("4A", "19"));
        }

        [TestMethod]
        [TestCategory("10")]
        public void SetCellContents_SetToVariable_OGVarHasDependents()
        {
            Spreadsheet ss = new Spreadsheet();
            List<string> answer = new List<string>() { "_t100", "B1", "A1" };

            ss.SetContentsOfCell("_t100", "10");
            ss.SetContentsOfCell("B1", "=(_t100 + 11) / 16");
            ss.SetContentsOfCell("A1", "=B1 * 10");


            Assert.IsTrue(ss.SetContentsOfCell("_t100", "2000").SequenceEqual(answer));
        }

        [TestMethod]
        [TestCategory("11")]
        public void SetCellContents_SetToNumber_OGVarHasNoDependents()
        {
            Spreadsheet ss = new Spreadsheet();
            List<string> answer = new List<string>() { "_t100" };

            Assert.IsTrue(ss.SetContentsOfCell("_t100", "10").SequenceEqual(answer));
        }

        [TestMethod]
        [TestCategory("12")]
        public void SetCellContents_SetToFormula_OGVarHasDependents()
        {
            Spreadsheet ss = new Spreadsheet();
            List<string> answer = new List<string>() { "A1", "B1", "C1" };

            ss.SetContentsOfCell("A1", "15");
            ss.SetContentsOfCell("B1", "=A1 - 22");
            ss.SetContentsOfCell("C1", "=B1 * 10 + A1");

            Assert.IsTrue(ss.SetContentsOfCell("A1", "50").SequenceEqual(answer));
        }

        [TestMethod]
        [TestCategory("13")]
        public void SetCellContents_SetToFormula_DirectCircularDependency()
        {
            Spreadsheet ss = new Spreadsheet();

            ss.SetContentsOfCell("_a1", "=_b1 + _c1");
            ss.SetContentsOfCell("_b1", "=_c1 * 10");

            Assert.ThrowsException<CircularException>(() => ss.SetContentsOfCell("_c1", "=_b1 * 5"));
            Assert.ThrowsException<CircularException>(() => ss.SetContentsOfCell("_c1", "=5 - _a1"));
        }

        [TestMethod]
        [TestCategory("14")]
        public void SetCellContents_HiddenCircularDependency()
        {
            Spreadsheet ss = new Spreadsheet();

            ss.SetContentsOfCell("A1", "=B1 - 5");
            ss.SetContentsOfCell("B1", "=C1 * 2");

            Assert.ThrowsException<CircularException>(() => ss.SetContentsOfCell("C1", "=A1 * 6"));
        }

        [TestMethod]
        [TestCategory("15")]
        public void SetCellContents_Example()
        {
            Spreadsheet ss = new Spreadsheet();
            List<string> answer = new List<string>() { "A1", "B1", "C1" };

            ss.SetContentsOfCell("A1", "69");
            ss.SetContentsOfCell("B1", "=A1 * 2");
            ss.SetContentsOfCell("C1", "=B1 * 2");

            Assert.IsTrue(ss.SetContentsOfCell("A1", "56").SequenceEqual(answer));
        }

        [TestMethod]
        [TestCategory("16")]
        public void SetCellContents_EmptyCell_And_GetNamesOfAllEmptyCell()
        {
            Spreadsheet ss = new Spreadsheet();
            List<string> answer = new List<string>() { "_bz55", "_bz57" };

            ss.SetContentsOfCell("_bz55", "5");
            ss.SetContentsOfCell("_bz56", "");
            ss.SetContentsOfCell("_bz57", "=bz_55");

            Assert.IsTrue(ss.GetNamesOfAllNonemptyCells().SequenceEqual(answer));
        }

        [TestMethod]
        [TestCategory("17")]
        public void TestCircularDependency()
        {
            Spreadsheet ss = new Spreadsheet();

            ss.SetContentsOfCell("a1", "7");
            ss.SetContentsOfCell("a1", "=2 + a2");

            Assert.ThrowsException<CircularException>(() => ss.SetContentsOfCell("a2", "=a1 - 5"));
        }

        [TestMethod]
        [TestCategory("18")]
        public void TestCircularDependency_2()
        {
            Spreadsheet ss = new Spreadsheet();

            ss.SetContentsOfCell("a1", "7");
            ss.SetContentsOfCell("a2", "=a1 + 10");
            ss.SetContentsOfCell("a3", "=a4 + a2 / 5");

            Assert.ThrowsException<CircularException>(() => ss.SetContentsOfCell("a1", "=a3 + 10"));
        }

        [TestMethod]
        [TestCategory("19")]
        public void SetCellContent_FormulaToFormula()
        {
            Spreadsheet ss = new Spreadsheet();
            List<string> answer = new List<string>() { "b13", "b12", "b14" };

            ss.SetContentsOfCell("b11", "90");
            ss.SetContentsOfCell("b12", "=b11 * 56");
            ss.SetContentsOfCell("b13", "50");
            ss.SetContentsOfCell("b14", "=b13");
            ss.SetContentsOfCell("b15", "b13");
            ss.SetContentsOfCell("b12", "=b13 + 56");

            Assert.IsTrue(ss.SetContentsOfCell("b13", "b15").SequenceEqual(answer));
        }

        [TestMethod]
        [TestCategory("20")]
        public void SetCellContent_FormulaToNumber()
        {
            Spreadsheet ss = new Spreadsheet();
            List<string> answer = new List<string>() { "A1" };

            ss.SetContentsOfCell("A1", "100");
            ss.SetContentsOfCell("A2", "=A1 + 10");
            ss.SetContentsOfCell("A2", "200");

            Assert.IsTrue(ss.SetContentsOfCell("A1", "5").SequenceEqual(answer));
        }

        [TestMethod]
        [TestCategory("21")]
        public void SetCellContent_FormulaToString()
        {
            Spreadsheet ss = new Spreadsheet();
            List<string> answer1 = new List<string>() { "su152", "obj268" };
            List<string> answer2 = new List<string>() { "m22" };

            ss.SetContentsOfCell("m22", "22");
            ss.SetContentsOfCell("jpz100", "10");
            ss.SetContentsOfCell("su152", "=jpz100 - 100");
            ss.SetContentsOfCell("obj268", "=su152 + e100");

            Assert.IsTrue(ss.SetContentsOfCell("su152", "m22").SequenceEqual(answer1));
            Assert.IsTrue(ss.SetContentsOfCell("m22", "23").SequenceEqual(answer2));
        }

        [TestMethod]
        [TestCategory("22")]
        public void SetCellContent_RemoveDependency()
        {
            Spreadsheet ss = new Spreadsheet();
            List<string> answer1 = new List<string>() { "A1" };
            List<string> answer2 = new List<string>() { "A2", "A1" };

            ss.SetContentsOfCell("A1", "100");
            ss.SetContentsOfCell("A2", "=A1");
            ss.SetContentsOfCell("A2", "100");
            ss.SetContentsOfCell("A1", "=A2 * 10 + 3");


            Assert.IsTrue(ss.SetContentsOfCell("A1", "=A2 * 1").SequenceEqual(answer1));
            Assert.IsTrue(ss.SetContentsOfCell("A2", "10").SequenceEqual(answer2));
        }

        [TestMethod]
        [TestCategory("23")]
        public void SetCellContent_SetEmptyCell()
        {
            Spreadsheet ss = new Spreadsheet();
            List<string> answer = new List<string>() { "A1", "A2" };

            ss.SetContentsOfCell("A1", "");
            ss.SetContentsOfCell("A2", "=10 - A1 * A1");

            Assert.IsTrue(ss.SetContentsOfCell("A1", "10").SequenceEqual(answer));
        }

        [TestMethod]
        [TestCategory("24")]
        public void GetNamesOfAllNonemptyCells()
        {
            Spreadsheet ss = new Spreadsheet();
            List<string> answer = new List<string>() { "A2", "A3" };

            ss.SetContentsOfCell("A1", "");
            ss.SetContentsOfCell("A2", "=A1 + 1 - A3");
            ss.SetContentsOfCell("A3", "=b14");
            ss.SetContentsOfCell("A5", "");

            Assert.IsTrue(ss.GetNamesOfAllNonemptyCells().SequenceEqual(answer));
        }

        [TestMethod]
        [TestCategory("25")]
        public void SerializationTest_BasicJsonSerialization()
        {
            JsonSerializerOptions options = new JsonSerializerOptions() { WriteIndented = true };
            Spreadsheet ss = new Spreadsheet();

            ss.SetContentsOfCell("A1", "5.0");
            ss.SetContentsOfCell("B3", "=A1 + 2");

            ss.Save("save.txt");
            string jsonString = JsonSerializer.Serialize(ss, options);
            string s = File.ReadAllText("save.txt");

            Assert.IsTrue(jsonString.Equals(s));
        }

        [TestMethod]
        [TestCategory("26")]
        public void Serailization_SerializeAndDeserialize()
        {
            JsonSerializerOptions options = new JsonSerializerOptions() { WriteIndented = true };
            Spreadsheet ss = new Spreadsheet();

            ss.SetContentsOfCell("A1", "5.0");
            ss.SetContentsOfCell("B3", "=A1 + 2");

            ss.Save("save2.txt");
            string jsonString = JsonSerializer.Serialize(ss, options);
            string s = File.ReadAllText("save2.txt");
            Assert.IsTrue(jsonString.Equals(s));

            Spreadsheet? ss2 = JsonSerializer.Deserialize<Spreadsheet>(File.ReadAllText("save2.txt"), options);
            if (ss2 != null)
            {
                ss2.Save("save3.txt");
            }
            jsonString = JsonSerializer.Serialize(ss2, options);
            s = File.ReadAllText("save3.txt");
            Assert.IsTrue(jsonString.Equals(s));

        }

        [TestMethod]
        [TestCategory("27")]
        public void ReplaceAndRecalculate()
        {
            Spreadsheet ss = new Spreadsheet();
            ss.SetContentsOfCell("A1", "=A2 + A3");
            ss.SetContentsOfCell("A2", "=A3 + 1");
            ss.SetContentsOfCell("A3", "5");

            Assert.IsTrue(ss.GetCellValue("A1").Equals(11.0));

            ss.SetContentsOfCell("A3", "10");
            Assert.IsTrue(ss.GetCellValue("A1").Equals(21.0));
            Assert.IsTrue(ss.GetCellValue("A2").Equals(11.0));
            Assert.IsTrue(ss.GetCellValue("A3").Equals(10.0));
        }

        [TestMethod]
        [TestCategory("28")]
        public void ThrowIllegalVariables()
        {
            Spreadsheet ss = new Spreadsheet();

            Assert.ThrowsException<InvalidNameException>(() => ss.SetContentsOfCell("$5s", "=A1 - 10"));
        }

        [TestMethod]
        [TestCategory("29")]
        public void ReturningEmptyString()
        {
            Spreadsheet ss = new Spreadsheet();

            ss.SetContentsOfCell("F41", "Hello!");
            ss.SetContentsOfCell("M45", "=56 - A1");

            Assert.IsTrue(ss.GetCellValue("M41").Equals(""));
            Assert.IsTrue(ss.GetCellContents("M42").Equals(""));
        }

        [TestMethod()]
        [TestCategory("30")]
        [ExpectedException(typeof(CircularException))]
        public void TestUndoCircular()
        {
            Spreadsheet s = new Spreadsheet();
            try
            {
                s.SetContentsOfCell("A11", "10");
                s.SetContentsOfCell("A10", "10");
                s.SetContentsOfCell("A1", "=A2+A3");
                s.SetContentsOfCell("A2", "=A10 - A11");
                s.SetContentsOfCell("A3", "30");
                s.SetContentsOfCell("A2", "=B5 + B11 / A3*A1");
            }
            catch (CircularException e)
            {
                Assert.IsTrue(s.GetCellValue("A2").Equals(0.0));
                throw e;
            }
        }

        [TestMethod()]
        [TestCategory("31")]
        public void TestInvalidName()
        {
            Spreadsheet ss = new Spreadsheet(s => s == s.ToUpper(), s => s, "1.0");
            Assert.ThrowsException<InvalidNameException>(() => ss.SetContentsOfCell("a1", "=A1 + 1"));
        }

        [TestMethod()]
        [TestCategory("32")]
        public void ReadFilesThatDoesntExist()
        {
            Assert.ThrowsException<SpreadsheetReadWriteException>(() => new Spreadsheet("savex.txt", s => true, s => s, "default"));
        }

        [TestMethod()]
        [TestCategory("33")]
        public void ReadFromExistedSpreadsheet()
        {
            JsonSerializerOptions options = new JsonSerializerOptions() { WriteIndented = true };
            string jsonString = "";
            string jsonString1 = "";

            Spreadsheet ss = new Spreadsheet("specialsave.txt", s => true, s => s, "default");
            if (ss != null)
            {
                jsonString = File.ReadAllText("specialsave.txt");
                ss.Save("specialsavev2.txt");
            }
            Spreadsheet ss1 = new Spreadsheet("specialsavev2.txt", s => true, s => s, "default");
            if (ss != null)
            {
                jsonString1 = File.ReadAllText("specialsavev2.txt");
            }

            Assert.IsTrue(jsonString.Equals(jsonString1));
        }

        [TestMethod()]
        [TestCategory("34")]
        public void ThrowVersionMismatch()
        {
            Assert.ThrowsException<SpreadsheetReadWriteException>(() => new Spreadsheet("specialsave.txt", s => true, s => s, "1.0"));
        }

        [TestMethod()]
        [TestCategory("35")]
        public void NullSpreadsheet()
        {
            Assert.ThrowsException<SpreadsheetReadWriteException>(() => new Spreadsheet("nullspreadsheet.txt", s => true, s => s, "default"));
        }

        [TestMethod]
        [TestCategory("36")]
        public void TestDirectoryNotFound()
        {
            Spreadsheet ss = new Spreadsheet();

            ss.SetContentsOfCell("A1", "10");
            ss.SetContentsOfCell("A2", "100");
            Assert.ThrowsException<SpreadsheetReadWriteException>(() => ss.Save("c:\\some\\local\\path\\on\\your\\drive"));
        }

        [TestMethod]
        [TestCategory("37")]
        public void EmptyCellTest()
        {
            Spreadsheet ss = new Spreadsheet();
            List<string> answer = new List<string>() { "A1", "A2" };

            ss.SetContentsOfCell("A1", "Hai");
            ss.SetContentsOfCell("A2", "Ho");

            Assert.IsTrue(ss.GetNamesOfAllNonemptyCells().SequenceEqual(answer));
        }

        // STRESS TESTS
        [TestMethod(), Timeout(2000)]
        [TestCategory("31")]
        public void TestStress1()
        {
            Spreadsheet s = new Spreadsheet();
            s.SetContentsOfCell("A1", "=B1+B2");
            s.SetContentsOfCell("B1", "=C1-C2");
            s.SetContentsOfCell("B2", "=C3*C4");
            s.SetContentsOfCell("C1", "=D1*D2");
            s.SetContentsOfCell("C2", "=D3*D4");
            s.SetContentsOfCell("C3", "=D5*D6");
            s.SetContentsOfCell("C4", "=D7*D8");
            s.SetContentsOfCell("D1", "=E1");
            s.SetContentsOfCell("D2", "=E1");
            s.SetContentsOfCell("D3", "=E1");
            s.SetContentsOfCell("D4", "=E1");
            s.SetContentsOfCell("D5", "=E1");
            s.SetContentsOfCell("D6", "=E1");
            s.SetContentsOfCell("D7", "=E1");
            s.SetContentsOfCell("D8", "=E1");
            IList<String> cells = s.SetContentsOfCell("E1", "=0");
            Assert.IsTrue(new HashSet<string>() { "A1", "B1", "B2", "C1", "C2", "C3", "C4", "D1", "D2", "D3", "D4", "D5", "D6", "D7", "D8", "E1" }.SetEquals(cells));
        }

        [TestMethod(), Timeout(2000)]
        [TestCategory("39")]
        public void TestStress3()
        {
            Spreadsheet s = new Spreadsheet();
            for (int i = 1; i < 200; i++)
            {
                s.SetContentsOfCell("A" + i, "=A" + (i + 1));
            }
            try
            {
                s.SetContentsOfCell("A150", "=A50");
                Assert.Fail();
            }
            catch (CircularException)
            {
            }
        }
    }
}
