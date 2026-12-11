using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using LibraryManagement.Data;
using LibraryManagement.UI;

namespace LibraryManagement
{
    internal static class Program
    {
        private static int Main()
        {
            // Always format dates and numbers the same way (2026-12-13, 12.50),
            // whatever the Windows language / calendar is.
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            try
            {
                Console.OutputEncoding = new UTF8Encoding(false);   // UTF-8 without BOM
            }
            catch (IOException)
            {
                // not important - keep the default encoding
            }

            if (!ConnectToDatabase())
            {
                Console.WriteLine("The program cannot continue without the database. Goodbye.");
                return 1;
            }

            new LibraryMenu().Run();
            return 0;
        }

        /// <summary>
        /// Connects to SQL Server. If LibraryDB is missing it offers to create it from the SQL script.
        /// If the server name is wrong the user can type another one (for example .\SQLEXPRESS).
        /// </summary>
        private static bool ConnectToDatabase()
        {
            while (true)
            {
                Console.WriteLine("Connecting to SQL Server: " + Database.ServerName + " ...");

                try
                {
                    if (!DatabaseSetup.IsReady())
                    {
                        Console.WriteLine("The database " + Database.DatabaseName + " does not exist (or is incomplete).");
                        if (!ConsoleHelper.Confirm("Create it now with the sample data from schema_and_data.sql?"))
                            return false;

                        DatabaseSetup.CreateFromScript();
                        ConsoleHelper.Success("Database created.");
                    }

                    ConsoleHelper.Success("Connected.");
                    return true;
                }
                catch (SqlException ex)
                {
                    ConsoleHelper.Error("SQL Server problem: " + ex.Message);
                    Console.WriteLine("Check that SQL Server (or LocalDB) is installed and running.");
                }
                catch (Exception ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }

                string server = ConsoleHelper.ReadLine("Type another server name (e.g. .\\SQLEXPRESS) or press Enter to quit: ");
                if (server.Length == 0)
                    return false;

                Database.ServerName = server;
            }
        }
    }
}
