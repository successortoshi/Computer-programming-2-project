using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;

namespace LibraryManagement.Data
{
    /// <summary>
    /// Checks that LibraryDB exists and, if the user agrees, creates it
    /// by running database/schema_and_data.sql (embedded inside the program).
    /// </summary>
    internal static class DatabaseSetup
    {
        private const string ScriptResourceName = "schema_and_data.sql";

        /// <summary>True when LibraryDB exists and contains the three tables.</summary>
        public static bool IsReady()
        {
            // Step 1: does the database exist? (ask the "master" database)
            using (SqlConnection master = new SqlConnection(Database.MasterConnectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT DB_ID(@Name)", master))
            {
                cmd.Parameters.AddWithValue("@Name", Database.DatabaseName);
                master.Open();
                object id = cmd.ExecuteScalar();
                if (id == null || id == DBNull.Value)
                    return false;
            }

            // Step 2: do the tables exist?
            const string sql = @"SELECT COUNT(*) FROM sys.tables
                                 WHERE name IN (N'Members', N'Books', N'Loans')";
            using (SqlConnection con = Database.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) == 3;
            }
        }

        /// <summary>Runs the whole SQL script (creates the database, tables and sample data).</summary>
        public static void CreateFromScript()
        {
            string script = ReadScript();

            using (SqlConnection con = new SqlConnection(Database.MasterConnectionString))
            {
                con.Open();
                foreach (string batch in SplitBatches(script))
                {
                    using (SqlCommand cmd = new SqlCommand(batch, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        /// <summary>
        /// SQL Server tools understand the word GO as "end of batch", but SqlCommand does not,
        /// so the script is cut at every line that contains only GO.
        /// </summary>
        internal static List<string> SplitBatches(string script)
        {
            List<string> batches = new List<string>();
            string[] parts = Regex.Split(script, @"^[ \t]*GO[ \t]*\r?$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

            foreach (string part in parts)
            {
                string text = part.Trim();
                if (text.Length > 0)
                    batches.Add(text);
            }
            return batches;
        }

        private static string ReadScript()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            using (Stream stream = assembly.GetManifestResourceStream(ScriptResourceName))
            {
                if (stream == null)
                    throw new InvalidOperationException("The SQL script is not embedded in the program. Run database/schema_and_data.sql manually.");

                using (StreamReader reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
        }
    }
}
