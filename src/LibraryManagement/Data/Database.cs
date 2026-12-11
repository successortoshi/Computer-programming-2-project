using System.Data.SqlClient;

namespace LibraryManagement.Data
{
    /// <summary>
    /// Holds the connection settings and creates SqlConnection objects.
    /// </summary>
    internal static class Database
    {
        public const string DatabaseName = "LibraryDB";

        /// <summary>
        /// SQL Server instance to connect to.
        /// (localdb)\MSSQLLocalDB is installed with Visual Studio.
        /// For SQL Server Express use  .\SQLEXPRESS  (the program also asks for it if the connection fails).
        /// </summary>
        public static string ServerName { get; set; } = @"(localdb)\MSSQLLocalDB";

        /// <summary>Connection to the library database.</summary>
        public static string ConnectionString
        {
            get { return Build(DatabaseName); }
        }

        /// <summary>Connection to the "master" database (used to check / create LibraryDB).</summary>
        public static string MasterConnectionString
        {
            get { return Build("master"); }
        }

        /// <summary>Returns a NEW, closed connection. The caller opens it inside a using block.</summary>
        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        private static string Build(string databaseName)
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
            builder.DataSource = ServerName;
            builder.InitialCatalog = databaseName;
            builder.IntegratedSecurity = true;      // Windows authentication
            builder.ConnectTimeout = 30;            // LocalDB can take a few seconds to start
            return builder.ConnectionString;
        }
    }
}
