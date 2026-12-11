using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace LibraryManagement.UI
{
    /// <summary>
    /// Small helpers for reading input safely and printing text/tables in the console.
    /// </summary>
    internal static class ConsoleHelper
    {
        // ------------------------------------------------------------ output

        public static void Header(string title)
        {
            try
            {
                Console.Clear();
            }
            catch (IOException)
            {
                // Console.Clear fails when the output is redirected to a file - just ignore it
            }

            Console.WriteLine(new string('=', 60));
            Console.WriteLine("  " + title);
            Console.WriteLine(new string('=', 60));
        }

        public static void Success(string message)
        {
            Write(message, ConsoleColor.Green);
        }

        public static void Warn(string message)
        {
            Write(message, ConsoleColor.Yellow);
        }

        public static void Error(string message)
        {
            Write("ERROR: " + message, ConsoleColor.Red);
        }

        private static void Write(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void Pause()
        {
            Console.WriteLine();
            ReadLine("Press Enter to continue...");
        }

        public static string Truncate(string text, int maxLength)
        {
            if (text == null)
                return "";
            return text.Length <= maxLength ? text : text.Substring(0, maxLength - 3) + "...";
        }

        public static string FormatDate(DateTime? date)
        {
            return date.HasValue ? date.Value.ToString("yyyy-MM-dd") : "-";
        }

        // ------------------------------------------------------------ input

        /// <summary>Shows the prompt and returns the trimmed line the user typed.</summary>
        public static string ReadLine(string prompt)
        {
            Console.Write(prompt);
            string line = Console.ReadLine();

            if (line == null)           // input stream closed (Ctrl+Z / Ctrl+D) - leave the program
            {
                Console.WriteLine();
                Environment.Exit(0);
            }
            return line.Trim();
        }

        /// <summary>Keeps asking until the user types something.</summary>
        public static string ReadRequired(string prompt)
        {
            while (true)
            {
                string text = ReadLine(prompt);
                if (text.Length > 0)
                    return text;
                Warn("This field cannot be empty.");
            }
        }

        /// <summary>Enter keeps the current value.</summary>
        public static string ReadOptional(string label, string currentValue)
        {
            string text = ReadLine(label + " [" + currentValue + "]: ");
            return text.Length == 0 ? currentValue : text;
        }

        /// <summary>Keeps asking until the user types a whole number between min and max.</summary>
        public static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                string text = ReadLine(prompt);
                int value;
                if (int.TryParse(text, out value) && value >= min && value <= max)
                    return value;
                Warn("Please enter a whole number between " + min + " and " + max + ".");
            }
        }

        /// <summary>Reads an ID (a positive whole number).</summary>
        public static int ReadId(string prompt)
        {
            return ReadInt(prompt, 1, int.MaxValue);
        }

        /// <summary>Same as ReadInt, but Enter keeps the current value.</summary>
        public static int ReadOptionalInt(string label, int currentValue, int min, int max)
        {
            while (true)
            {
                string text = ReadLine(label + " [" + currentValue + "]: ");
                if (text.Length == 0)
                    return currentValue;

                int value;
                if (int.TryParse(text, out value) && value >= min && value <= max)
                    return value;
                Warn("Please enter a whole number between " + min + " and " + max + ".");
            }
        }

        public static bool Confirm(string question)
        {
            while (true)
            {
                string answer = ReadLine(question + " (y/n): ").ToLowerInvariant();
                if (answer == "y" || answer == "yes")
                    return true;
                if (answer == "n" || answer == "no")
                    return false;
            }
        }

        // ------------------------------------------------------------ tables

        /// <summary>Prints any DataTable (used by the GROUP BY reports) with automatic column widths.</summary>
        public static void PrintTable(DataTable table)
        {
            if (table.Rows.Count == 0)
            {
                Warn("No data.");
                return;
            }

            const int maxWidth = 40;
            int columns = table.Columns.Count;
            int[] widths = new int[columns];

            for (int c = 0; c < columns; c++)
            {
                widths[c] = table.Columns[c].ColumnName.Length;
                foreach (DataRow row in table.Rows)
                    widths[c] = Math.Max(widths[c], FormatCell(row[c]).Length);
                widths[c] = Math.Min(widths[c], maxWidth);
            }

            string line = "";
            for (int c = 0; c < columns; c++)
                line += Truncate(table.Columns[c].ColumnName, widths[c]).PadRight(widths[c] + 2);
            Console.WriteLine(line);
            Console.WriteLine(new string('-', line.Length));

            foreach (DataRow row in table.Rows)
            {
                line = "";
                for (int c = 0; c < columns; c++)
                    line += Truncate(FormatCell(row[c]), widths[c]).PadRight(widths[c] + 2);
                Console.WriteLine(line);
            }
        }

        private static string FormatCell(object value)
        {
            if (value == null || value == DBNull.Value)
                return "-";
            if (value is DateTime)
                return ((DateTime)value).ToString("yyyy-MM-dd");
            return Convert.ToString(value);
        }

        // ------------------------------------------------------------ errors

        /// <summary>Turns a SQL Server error number into a message a user can understand.</summary>
        public static string DescribeSqlError(SqlException ex)
        {
            switch (ex.Number)
            {
                case 547:   // FOREIGN KEY / CHECK constraint
                    return "The operation conflicts with related data. For example: the record is used by a loan, " +
                           "or the number of copies would become lower than the copies currently on loan.";
                case 2627:  // PRIMARY KEY / UNIQUE violation
                case 2601:
                    return "This record already exists.";
                case 4060:  // cannot open database
                    return "Database LibraryDB could not be opened. Run database/schema_and_data.sql first.";
                default:
                    return "Database error " + ex.Number + ": " + ex.Message;
            }
        }
    }
}
