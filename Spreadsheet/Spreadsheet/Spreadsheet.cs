using SpreadsheetUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SS
{
    public class Spreadsheet : AbstractSpreadsheet
    {
        private Dictionary<string, Cell> cells;
        private DependencyGraph graph;
        private Func<string, bool> isValid;
        private Func<string, string> normalize;
        public Dictionary<string, Cell> Cells
        {
            get { return cells; }
        }

        [JsonConstructor]
        public Spreadsheet(Dictionary<string, Cell> Cells, string version) : base(version)
        {
            this.cells = Cells;
            this.graph = new DependencyGraph();
            isValid = s => true;
            normalize = s => s;
        }

        /// <summary>
        /// Simple empty spreadsheet that takes no argument.
        /// </summary>
        public Spreadsheet() : base("default")
        {
            cells = new Dictionary<string, Cell>();
            graph = new DependencyGraph();
            isValid = s => true;
            normalize = s => s;
        }

        /// <summary>
        /// Empty spreadsheet that has a validator and normalizer
        /// </summary>
        /// <param name="isValid">The validator.</param>
        /// <param name="normalize">The normalizer.</param>
        /// <param name="version">The version of the Spreadsheet.</param>
        public Spreadsheet(Func<string, bool> isValid, Func<string, string> normalize, string version) : base(version)
        {
            cells = new Dictionary<string, Cell>();
            graph = new DependencyGraph();
            this.isValid = isValid;
            this.normalize = normalize;
        }

        /// <summary>
        /// A loaded Spreadsheet that is from "filepath" contains a validator, normalizer, and a version.
        /// </summary>
        /// <param name="filepath">The location to pull the saved Spreadsheet from.</param>
        /// <param name="isValid">The validator.</param>
        /// <param name="normalize">The normalizer.</param>
        /// <param name="version">The version of the Spreadsheet.</param>
        /// <exception cref="SpreadsheetReadWriteException">Thrown when there are issues related to the reading, writing of files.</exception>
        public Spreadsheet(string filepath, Func<string, bool> isValid, Func<string, string> normalize, string version) : base (version)
        {
            //If a file doesn't exist with the provided filepath, throw exception.
            if (!File.Exists(filepath))
            {
                throw new SpreadsheetReadWriteException("File doesn't exist.");
            }

            cells = new Dictionary<string, Cell>();
            graph = new DependencyGraph();
            this.isValid = isValid;
            this.normalize = normalize;

            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions() { WriteIndented = true };

                //Deserialize the saved spreadsheed.
                Spreadsheet? newSpreadsheet = JsonSerializer.Deserialize<Spreadsheet>(File.ReadAllText(filepath), options);

                if (newSpreadsheet != null)
                {
                    //Check if the verison of the saved worksheet 
                    if (newSpreadsheet.Version != version)
                    {
                        throw new SpreadsheetReadWriteException("The versions are not the same.");
                    }

                    foreach (KeyValuePair<string, Cell> entry in newSpreadsheet.cells)
                    {
                        //Set the cell of the current spreadsheet to "entry.Key" and its value to "entry.Value.StringForm."
                        SetContentsOfCell(entry.Key, (string)entry.Value.StringForm);
                    }
                }
            }
            catch (Exception)
            {
                throw new SpreadsheetReadWriteException("File format is wrong or file is empty!");
            }
        }


        /// <summary>
        /// Get content of the wanted cell. If the name is invalid, throw Exception.
        /// </summary>
        /// <param name="name">The cell with wanted content.</param>
        /// <returns>The content of the "name" cell.</returns>
        public override object GetCellContents(string name)
        {
            ThrowIllegalVariableNames(name);

            ///Check if the cell with "name" is empty, if it's empty, return "".
            if (!cells.ContainsKey(normalize(name)))
            {
                return "";
            }

            return cells[normalize(name)].content;
        }

        /// <summary>
        /// Return the value of cell "name" from the Spreadsheet.
        /// Value can be a number(double), string or a Formula.
        /// </summary>
        /// <param name="name">The cell.</param>
        /// <returns>The value that the cell carry.</returns>
        public override object GetCellValue(string name)
        {
            ThrowIllegalVariableNames(name);
            ThrowInvalidVariable(name, isValid);

            //Return an empty string for empty cell.
            if (!cells.ContainsKey(name))
            {
                return "";
            }

            //If cell content tyoe is a number or string, just return the content.
            if (cells[name].cellContentType == "double" || cells[name].cellContentType == "string")
            {
                return cells[name].content;
            }
            //Else if cell content type is a Formula, return the value of that Formula.
            else
            {
                return cells[name].value;
            }
        }

        /// <summary>
        /// Return all non-empty cell. 
        /// </summary>
        /// <returns>All non-empty cell.</returns>
        public override IEnumerable<string> GetNamesOfAllNonemptyCells()
        {
            List<string> setofCellNames = new List<string>();

            foreach (string cellName in cells.Keys)
            {
                if (!IsCellEmpty(cells[cellName]))
                {
                    setofCellNames.Add(normalize(cellName));
                }
            }

            return setofCellNames;
        }


        /// <summary>
        /// According to the cell name and it's content. Different method will be call to set 
        /// the content of the cell "name" accordingly. 
        /// 
        /// If content parses as double, the content becomes that double.
        /// 
        /// If content is a string that begins with '='. Parse the remainder as Formula f.
        ///     + If remainder can't be parse as a Formula, FormulaFormatException is thrown.
        ///     + If changing content causes CircularDependency, CircularDepencyException is thrown.
        ///     + Else, content becomes f.
        /// 
        /// If there are no exception thrown, return a list of cell "name" dependents in an 
        /// order so that when it's being re-evaluated, the all dependants will always have
        /// the correct values for its operations.
        /// 
        /// </summary>
        /// <param name="name">The cell.</param>
        /// <param name="content">The content that the cell should be set to.</param>
        /// <returns></returns>
        public override IList<string> SetContentsOfCell(string name, string content)
        {
            ThrowIllegalVariableNames(name);
            ThrowInvalidVariable(name, isValid);

            //Check if the "content" can be parse as a double...
            if (double.TryParse(content, out double d)) 
            {
                //If it can be parse as a double, set cell "name" content to d.
                SetCellContents(name, d);
            }
            //Check if the "content" include a '=' at the beginning...
            else if (Regex.IsMatch(content, @"^="))
            {
                SetCellContents(name, new Formula(content.Remove(0,1), normalize, isValid));      //new Formula(content.Remove(0)) = A new Formula that takes in the remainder of content.
            }
            //Check if the "content" is a string with no preceeding '='
            else
            {
                SetCellContents(name, content);
            }

            Changed = true;

            List<string> cellsToRecalculate = GetCellsToRecalculate(name).ToList();
            Recalculate(cellsToRecalculate);

            return GetCellsToRecalculate(name).ToList();
        }

        /// <summary>
        /// Change the content of a cell into a numerical value. 
        /// </summary>
        /// <param name="name">The cell with a value to be changed.</param>
        /// <param name="number">The numerical value to be set to the cell "name."</param>
        /// <returns>A list including the cell's name and all other dependents of the cell (directly or indirectly).</returns>
        protected override IList<string> SetCellContents(string name, double number)
        {
            //Check if the cell exist, if it doesn't -> Add a new cell into the dictionary under the key "name"
            //with the numeric value "number" as its content. 
            if (!cells.ContainsKey(name))
            {
                cells.Add(name, new Cell(number));
            }
            else
            {
                //Check if the cell hold a formula with variables...
                if (cells[name].cellContentType == "Formula")
                {
                    //If the cell hold a Formula, loop through the Formula and
                    //remove all dependencies between the cell "name" and the
                    //variables in the Formula.
                    RemoveDependency(name);
                }

                //Access the cell through spreadsheet Dictionary, determine the key and set the numerical value to the cell's content.
                cells[name].StringForm = number.ToString();
                cells[name].content = number;
                cells[name].value = number;
                cells[name].cellContentType = "double";

            }

            List<string> cellsToRecalculate = GetCellsToRecalculate(name).ToList();

            return cellsToRecalculate;
        }

        /// <summary>
        /// Change the content of a cell into a string value.
        /// </summary>
        /// <param name="name">The cell with a value to be changed.</param>
        /// <param name="text">The text value to be set to the cell "name."</param>
        /// <returns>A list including the cell's name and all other dependents of the cell (directly or indirectly).</returns>
        /// <exception cref="NotImplementedException"></exception>
        protected override IList<string> SetCellContents(string name, string text)
        {
            //Check if the cell exist, if it doesn't -> Add a new cell into the dictionary under the key "name"
            //with the text value "text" as its content. 
            if (!cells.ContainsKey(name))
            {
                cells.Add(name, new Cell(text));
            }
            else
            {
                //Check if the cell hold a formula with variables...
                if (cells[name].cellContentType == "Formula")
                {
                    //If the cell hold a Formula, loop through the Formula and
                    //remove all dependencies between the cell "name" and the
                    //variables in the Formula.
                    RemoveDependency(name);
                }

                //Access the cell through spreadsheet Dictionary, determine the key and set the text value to the cell's content.
                cells[name].content = text;
                cells[name].cellContentType = "string";
            }

            List<string> cellsToRecalculate = GetCellsToRecalculate(name).ToList();

            return cellsToRecalculate;
        }

        /// <summary>
        /// Change the content of the cell into a Formula.
        /// </summary>
        /// <param name="name">The cell with a value to be changed.</param>
        /// <param name="formula">The Formula to be set to the cell "name."</param>
        /// <returns>A list including the cell's name and all other dependents of the cell (directly or indirectly).</returns>
        protected override IList<string> SetCellContents(string name, Formula formula)
        {
            HashSet<string> variables = new();

            //Check if the cell exist, if it doesn't -> Add a new cell into the dictionary under the key "name"
            //with the Formula value "Formula" as its content.
            if (!cells.ContainsKey(name))
            {
                //Add a new cell with the formula as content and formula.Evaluate() as value.
                 cells.Add(name, new Cell(formula, formula.Evaluate(LookUp)));

                //Attempt to create new dependency with cell "name" and the variables within Formula f.
                try 
                {
                    foreach (string s in formula.GetVariables().ToList())
                    {
                        graph.AddDependency(s, name);

                        //Add all the varibles that was added to the DGraph.
                        variables.Add(s);
                    }

                    GetCellsToRecalculate(name);
                }
                //If a CircularException is thrown during the search, revert the changes.
                catch(Exception)
                {
                    //Set cell content and type back to "" and string (Representing an empty cell).
                    cells[name].content = "";
                    cells[name].cellContentType = "string";

                    //Access all the variable(s) dependencies that were changed recently and remove them.
                    foreach (string s in variables)
                    {
                        graph.RemoveDependency(s, name);
                    }

                    throw;
                }
            }
            //If the cell already existed, proceed...
            else 
            {
                //Save the content, value and type of the cell.
                object cachedObject = cells[name].content;
                object cachedValue = cells[name].value;
                string cachedStringForm = cells[name].StringForm;
                string cachedType = cells[name].cellContentType;

                //Check if the cell hold a formula with variables...
                if (cells[name].cellContentType == "Formula")
                {
                    //If the cell hold a Formula, remove all dependencies
                    //between the cell "name" and the variables in the Formula.
                    RemoveDependency(name);
                }

                //Attempt to set the cell content and type to formula and "Formula" 
                try
                {
                    //Replace the content, value and type of the new cell with Formula formula, formula.Evaluate and Formula formula.
                    cells[name].content = formula;
                    cells[name].value = formula.Evaluate(LookUp);
                    cells[name].StringForm = "=" + formula;
                    cells[name].cellContentType = "Formula";

                    //Loop through all the variable of Forumla "formula", if Formula contains a variable,
                    //add dependency between the variable(dependant) and s(dependee).
                    foreach (string s in formula.GetVariables().ToList())
                    {
                        graph.AddDependency(s, name);

                        //Add all the varibles that was added to the DGraph.
                        variables.Add(s);
                    }

                    GetCellsToRecalculate(name);
                }
                //If a CircularDependency is thrown, set the content and type back to the stored values.
                catch (Exception)
                {
                    cells[name].content = cachedObject;
                    cells[name].value = cachedValue;
                    cells[name].StringForm = cachedStringForm;
                    cells[name].cellContentType = cachedType;

                    //Access all the variable(s) dependencies that were changed and remove them.
                    foreach (string s in variables)
                    {
                        graph.RemoveDependency(s, name);
                    }

                    throw;
                }
            }

            List<string> cellsToRecalculate = GetCellsToRecalculate(name).ToList();

            return cellsToRecalculate;
        }

        /// <summary>
        /// Return a collection of all direct dependents of cell "name."
        /// </summary>
        /// <param name="name">The cell.</param>
        /// <returns>A collection of all direct dependants.</returns>
        protected override IEnumerable<string> GetDirectDependents(string name)
        {
            return graph.GetDependents(name).ToList();
        }
        
        /// <summary>
        /// Save the Spreadsheet with all its current values/attributes to a file.
        /// If file doesn't exist, make a new file.
        /// </summary>
        /// <param name="filename">The filename to store to or create.</param>
        public override void Save(string filename)
        {
            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions() { WriteIndented = true };
                File.WriteAllText(filename, JsonSerializer.Serialize(this, options));
                Changed = false;
            }
            catch (DirectoryNotFoundException)
            {
                throw new SpreadsheetReadWriteException("The directory was not found.");
            }
             
        }

        //---------------------------------------------------SELF-IMPLEMENTED METHODS---------------------------------------------------//
        /// <summary>
        /// Check if cell name is legal according to the wanted default syntax.
        /// Should be use with ThrowInvalidVariable.
        /// </summary>
        /// <param name="s">The cell name to check.</param>
        private void ThrowIllegalVariableNames(string s)
        {
            if (!Regex.IsMatch(s, @"^[a-zA-Z_][a-zA-Z0-9_]*$"))
            {
                throw new InvalidNameException();
            }
        }

        /// <summary>
        /// Check if cell name is valid according to the wanted syntax provide by the user.
        /// Should be use with ThrowIllegalVariable.
        /// </summary>
        /// <param name="s">The cell name to check.</param>
        private void ThrowInvalidVariable(string s, Func<string, bool> isValid)
        {
            if (!isValid(s))
            {
                throw new InvalidNameException();
            }
        }

        /// <summary>
        /// Remove all depencies that was established between the cell name and the vars inside 
        /// the Cell content (Formula).
        /// </summary>
        /// <param name="name">The name of the Cell holding the Formula</param>
        private IList<string> RemoveDependency(string name)
        {
            Formula f = (Formula)cells[name].content;
            HashSet<string> variables = (HashSet<string>)f.GetVariables();

            foreach (string s in variables)
            {
                graph.RemoveDependency(s, name);
            }

            return variables.ToList();
        }

        /// <summary>
        /// Check for empty Cell.
        /// </summary>
        /// <param name="cell">The cell in question.</param>
        /// <returns>Indication wheter if cell is empty.</returns>
        private bool IsCellEmpty(Cell cell)
        {
            if (cell.cellContentType == "string")
            {
                if (String.IsNullOrEmpty((string)cell.content))
                {
                    return true;
                }
            }
            
            return false;
            
        }

        /// <summary>
        /// Look up the value of variables within a Formula and return its value.
        /// </summary>
        /// <returns>A collection of all the variables </returns>
        private double LookUp(string name)
        {
            try
            {
                return (double)GetCellValue(name);
            }
            catch (Exception)
            {
                throw new ArgumentException("Inavlid argument");
            }
           
        }

        /// <summary>
        /// Recalculate all value of cells taken out from an IEnumberable. Should be use with GetCellsToRecalculate.
        /// </summary>
        /// <param name="cellsToRecalculate">The list of cells that need to be recalculated.</param>
        private void Recalculate(List<string> cellsToRecalculate)
        {
            foreach (string name in cellsToRecalculate)
            {
                if (cells[name].cellContentType == "Formula")
                {
                    Formula f = (Formula)cells[name].content;
                    cells[name].value = f.Evaluate(LookUp);
                }
            }
        }
    }

    /// <summary>
    /// The object that's associated with the TKey within the spreadsheet. A Cell
    /// can store an object that either a string, double or a Formula. The cell
    /// has either a type (represented by a string) that's a "string", "double"
    /// or "Formula". It also store a content and a value.
    /// 
    /// Cell also store a StringForm that's used to display it's content while
    /// in JSON file.
    /// </summary>
    public class Cell
    {
        private string _StringForm;
        private string _cellContentType = "";
        private object _content;
        private object _value;

        [JsonIgnore]
        public string cellContentType
        {
            get
            {
                return _cellContentType;
            }
            set
            {
                _cellContentType = value;
            }
        }
        [JsonIgnore]
        public object content
        {
            get
            {
                return _content;
            }
            set 
            { 
                _content = value;
            }
        }
        [JsonIgnore]
        public object value
        {
            get
            {
                return _value;
            }

            set
            {
                _value = value;
            }
        }

        public string StringForm
        {
            get
            {
                return _StringForm;
            }

            set
            {
                _StringForm = value;
            }
        }


        /// <summary>
        /// Multiple construtors for different types of contents that can be send into cell.
        /// </summary>
        /// <param name="content">The content to be send into a cell.</param>
        [JsonConstructor]
        public Cell(string StringForm)
        {
            this._content = StringForm;
            _value = StringForm;
            this._StringForm = StringForm;
            _cellContentType = "string";
        }

        public Cell(double content)
        {
            this._content = (double)content;
            _value = content;
            this._StringForm = content.ToString();
            _cellContentType = "double";
        }

        public Cell(Formula content, object value)
        {
            this._content = (Formula)content;
            _value = value;
            this._StringForm = "=" + content.ToString();
            _cellContentType = "Formula";
        }
    }
}
