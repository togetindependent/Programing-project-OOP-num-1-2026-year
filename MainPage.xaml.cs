
//Zhylinskyi Oleksandr K-24

using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Compatibility;
using System;
using System.Collections.Generic;
using Grid = Microsoft.Maui.Controls.Grid;




namespace LAB_1__OOP
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        const int CountColumn = 20;
        const int CountRow = 50;

        public MainPage()
        {
            InitializeComponent();
            CreateGrid();
        }



        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }


        private void OnNewPageBtnClicked(object sender, EventArgs e)
        {
            var newPage = new NewPage();

            Navigation.PushAsync(newPage);
        }

        private void OnSecondNewPageBtnClicked(object sender, EventArgs e)
        {
            var secondnewpage = new SecondNewPage();

            Navigation.PushAsync(secondnewpage);
        }

        private void OnManualNewPageBtnClicked(object sender, EventArgs e)
        {
            var manualnewpage = new ManualNewPage();

            Navigation.PushAsync(manualnewpage);
        }



        private void CreateGrid()
        {
            AddColumnsAndColumnLabels();
            AddRowsAndCellEntries();
        }

        private void AddColumnsAndColumnLabels()
        {

            for (int col = 0; col < CountColumn + 1; col++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition());

                if (col > 0)
                {
                    var label = new Label
                    {
                        Text = GetColumnName(col),
                        VerticalOptions = LayoutOptions.Center,
                        HorizontalOptions = LayoutOptions.Center
                    };

                    Grid.SetRow(label, 0);
                    Grid.SetColumn(label, col);
                    grid.Children.Add(label);
                }
            }
        }



        private void AddRowsAndCellEntries()
        {
        
            for (int row = 0; row < CountRow; row++)
            {
                grid.RowDefinitions.Add(new RowDefinition());

                var label = new Label
                {
                    Text = (row + 1).ToString(),
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center
                };
                Grid.SetRow(label, row + 1);
                Grid.SetColumn(label, 0);
                grid.Children.Add(label);
ту
                for (int col = 0; col < CountColumn; col++)
                {
                    var entry = new Entry
                    {
                        Text = "",
                        VerticalOptions = LayoutOptions.Center,
                        HorizontalOptions = LayoutOptions.Center
                    };
                    entry.Unfocused += Entry_Unfocused;  
                    Grid.SetRow(entry, row + 1);
                    Grid.SetColumn(entry, col + 1);
                    grid.Children.Add(entry);
                }
            }
        }
        private string GetColumnName(int colIndex)
        {
            int dividend = colIndex;
            string columnName = string.Empty;

            while (dividend > 0)
            {
                int modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo) + columnName;
                dividend = (dividend - modulo) / 26;
            }

            return columnName;
        }








        //n m



        private readonly Dictionary<Entry, string> formulas = new();

        private string expr = "";
        private int pos;
        private HashSet<Entry> visiting = new();

      
        private Entry? GetCell(int row, int col)
        {
            return grid.Children.OfType<Entry>()
                .FirstOrDefault(e => Grid.GetRow(e) == row && Grid.GetColumn(e) == col);
        }

        private int ColumnNameToIndex(string name)
        {
            int result = 0;
            foreach (char ch in name)
                result = result * 26 + (ch - 'A' + 1);
            return result;
        }

        private long EvaluateFormula(string formula, HashSet<Entry> visited)
        {
           
            string oldExpr = expr;
            int oldPos = pos;
            var oldVisiting = visiting;

            expr = formula.Replace(" ", "").ToUpper();
            pos = 0;
            visiting = visited;

            try
            {
                long value = ParseExpression();
                if (pos < expr.Length)
                    throw new FormatException("Unexpected symbol: " + expr[pos]);
                return value;
            }
            finally
            {
                expr = oldExpr;
                pos = oldPos;
                visiting = oldVisiting;
            }
        }

       
        private void Expect(char ch)
        {
            if (pos >= expr.Length || expr[pos] != ch)
                throw new FormatException("Expected '" + ch + "'");
            pos++;
        }

        private long ParseUnary()
        {
            if (pos < expr.Length && expr[pos] == '-') { pos++; return -ParseUnary(); }
            if (pos < expr.Length && expr[pos] == '+') { pos++; return ParseUnary(); }
            return ParsePower();
        }


        private bool Match(string word)
        {
            if (expr.Substring(pos).StartsWith(word, StringComparison.Ordinal))
            {
                pos += word.Length;
                return true;
            }
            return false;
        }

        private long ParseModDiv()
        {
            long result = ParseUnary();
            while (true)
            {
                if (Match("MOD"))
                {
                    long right = ParseUnary();
                    if (right == 0) throw new DivideByZeroException();
                    result %= right;
                }
                else if (Match("DIV"))
                {
                    long right = ParseUnary();
                    if (right == 0) throw new DivideByZeroException();
                    result /= right;
                }
                else break;
            }
            return result;
        }

        private long ParsePrimary()
        {
            if (pos >= expr.Length)
                throw new FormatException("Incomplete expression");

            char c = expr[pos];

            if (c == '(')
            {
                pos++;
                long value = ParseExpression();
                Expect(')');
                return value;
            }

            if (char.IsDigit(c))
            {
                int start = pos;
                while (pos < expr.Length && char.IsDigit(expr[pos])) pos++;
                if (!long.TryParse(expr.Substring(start, pos - start), out long number))
                    throw new FormatException("Number is too large");
                return number;
            }

            if (char.IsLetter(c))
            {
                int start = pos;
                while (pos < expr.Length && char.IsLetter(expr[pos])) pos++;
                string name = expr.Substring(start, pos - start);

                if ((name == "MAX" || name == "MIN") && pos < expr.Length && expr[pos] == '(')
                {
                    pos++;
                    long x = ParseExpression();
                    Expect(',');
                    long y = ParseExpression();
                    Expect(')');
                    return name == "MAX" ? Math.Max(x, y) : Math.Min(x, y);
                }

                start = pos;
                while (pos < expr.Length && char.IsDigit(expr[pos])) pos++;
                if (!int.TryParse(expr.Substring(start, pos - start), out int row))
                    throw new FormatException("Bad cell reference");

                return GetCellValue(row, ColumnNameToIndex(name));
            }

            throw new FormatException("Unknown symbol: " + c);
        }

        private long ParseExpression()
        {
            long result = ParseModDiv();
            while (pos < expr.Length && (expr[pos] == '+' || expr[pos] == '-'))
            {
                char op = expr[pos++];
                long right = ParseModDiv();
                result = (op == '+') ? checked(result + right) : checked(result - right);
            }
            return result;
        }

        private long ParsePower()
        {
            long baseValue = ParsePrimary();

            if (pos < expr.Length && expr[pos] == '^')
            {
                pos++;
                long exponent = ParseUnary();
                if (exponent < 0 || exponent > 100)
                    throw new ArgumentException("Smth wrong wuth exponent");

                long result = 1;
                for (long i = 0; i < exponent; i++)
                    result = checked(result * baseValue);
                return result;
            }
            return baseValue;
        }

       
        private long GetCellValue(int row, int col)
        {
            var cell = GetCell(row, col) ?? throw new FormatException("No such cell");

            if (!visiting.Add(cell))
                throw new InvalidOperationException("Error - the Circular loop");

            try
            {
                string text = formulas.TryGetValue(cell, out var f) ? f : (cell.Text ?? "");

                if (string.IsNullOrWhiteSpace(text))
                    return 0;                                        

                if (text.StartsWith("="))
                    return EvaluateFormula(text.Substring(1), visiting);   

                if (long.TryParse(text, out long number))
                    return number;                                   

                throw new FormatException("Cell does not contain a number");
            }
            finally
            {
                visiting.Remove(cell);
            }
        }

        private void CalculateButton_Clicked(object sender, EventArgs e)
        {
      
            foreach (var entry in grid.Children.OfType<Entry>())
            {
                if (entry.Text != null && entry.Text.StartsWith("="))
                    formulas[entry] = entry.Text;
            }

            foreach (var (entry, formula) in formulas.ToList())
            {
                try
                {
                    long value = EvaluateFormula(formula.Substring(1), new HashSet<Entry> { entry });
                    entry.Text = value.ToString();
                }
                catch (Exception)
                {
                    entry.Text = "#ERROR";
                }
            }
        }

        private bool expressionMode = false;

        private void ModeButton_Clicked(object sender, EventArgs e)
        {
            expressionMode = !expressionMode;

            if (expressionMode)
            {
                foreach (var entry in grid.Children.OfType<Entry>())
                {
                    if (entry.Text != null && entry.Text.StartsWith("="))
                        formulas[entry] = entry.Text;
                }

                foreach (var (entry, formula) in formulas)
                    entry.Text = formula;

                ModeBtn.Text = "Режим: вираз";
            }
            else
            {
                CalculateButton_Clicked(sender, e); 
                ModeBtn.Text = "Режим: значення";
            }
        }


        private void Entry_Unfocused(object? sender, FocusEventArgs e)
        {
            var entry = (Entry)sender!;
            if (entry.Text != null && entry.Text.StartsWith("="))
                formulas[entry] = entry.Text;
            else
                formulas.Remove(entry);
        }


        private void Entry_Focused(object? sender, FocusEventArgs e)
        {
            var entry = (Entry)sender!;
            if (formulas.TryGetValue(entry, out var formula))
                entry.Text = formula;
        }








        // end n m


        private void SaveButton_Clicked(object sender, EventArgs e)
        {
            // Обробка кнопки "Зберегти"
        }

        private void ReadButton_Clicked(object sender, EventArgs e)
        {
            // Обробка кнопки "Прочитати"
        }

        private async void ExitButton_Clicked(object sender, EventArgs e)
        {
            bool answer = await DisplayAlert("Підтвердження", "Ви дійсно хочете вийти?", "Так", "Ні");
            if (answer)
            {
                System.Environment.Exit(0);
            }
        }

        private async void HelpButton_Clicked(object sender, EventArgs e)
        {
            await DisplayAlert("Довідка", "Лабораторна робота 1. Oleksandr Zhylinskyi", "ОК");
        }

        private void DeleteRowButton_Clicked(object sender, EventArgs e)
        {
            if (grid.RowDefinitions.Count > 1)
            {
                int lastRowIndex = grid.RowDefinitions.Count - 1;
                grid.RowDefinitions.RemoveAt(lastRowIndex);
                grid.Children.RemoveAt(lastRowIndex * (CountColumn + 1));
                for (int col = 0; col < CountColumn; col++)
                {
                    grid.Children.RemoveAt((lastRowIndex * CountColumn) + col + 1); 
                }
            }
        }

        private void DeleteColumnButton_Clicked(object sender, EventArgs e)
        {
            if (grid.ColumnDefinitions.Count > 1)
            {
                int lastColumnIndex = grid.ColumnDefinitions.Count - 1;
                grid.ColumnDefinitions.RemoveAt(lastColumnIndex);
                grid.Children.RemoveAt(lastColumnIndex); 
                for (int row = 0; row < CountRow; row++)
                {
                    grid.Children.RemoveAt(row * (CountColumn + 1) + lastColumnIndex + 1); 
                }
            }
        }

        private void AddRowButton_Clicked(object sender, EventArgs e)
        {
            int newRow = grid.RowDefinitions.Count;

           
            grid.RowDefinitions.Add(new RowDefinition());

            var label = new Label
            {
                Text = newRow.ToString(),
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center
            };
            Grid.SetRow(label, newRow);
            Grid.SetColumn(label, 0);
            grid.Children.Add(label);

            for (int col = 0; col < CountColumn; col++)
            {
                var entry = new Entry
                {
                    Text = "",
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center
                };

                entry.Unfocused += Entry_Unfocused;

                Grid.SetRow(entry, newRow);
                Grid.SetColumn(entry, col + 1);
                grid.Children.Add(entry);
            }
        }








    }
}