using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibraryManagement.Models;

namespace LibraryManagement.Data
{
    /// <summary>
    /// Statistics and reports.
    /// - Simple counts use ExecuteScalar.
    /// - GROUP BY reports use SqlDataAdapter + DataTable.
    /// - Overdue count, fines, average and utilization are calculated in C#.
    /// </summary>
    internal class ReportRepository
    {
        private readonly LoanRepository _loans = new LoanRepository();

        /// <summary>Builds the numbers for the statistics screen.</summary>
        public LibrarySummary GetSummary()
        {
            LibrarySummary summary = new LibrarySummary();
            summary.TotalTitles = Count("SELECT COUNT(*) FROM Books");
            summary.TotalCopies = Count("SELECT ISNULL(SUM(TotalCopies), 0) FROM Books");
            summary.TotalMembers = Count("SELECT COUNT(*) FROM Members");
            summary.TotalLoans = Count("SELECT COUNT(*) FROM Loans");

            // Overdue loans and fines are calculated here in C# using the Loan class
            List<Loan> activeLoans = _loans.GetActiveLoans();
            summary.ActiveLoans = activeLoans.Count;
            foreach (Loan loan in activeLoans)
            {
                if (loan.DaysOverdue(DateTime.Today) > 0)
                {
                    summary.OverdueLoans++;
                    summary.OutstandingFines += loan.CalculateFine(DateTime.Today);
                }
            }
            return summary;
        }

        /// <summary>How many loans each member made (LEFT JOIN keeps members with no loans).</summary>
        public DataTable LoansPerMember()
        {
            const string sql =
                @"SELECT m.FullName AS Member,
                         COUNT(l.LoanID) AS TotalLoans,
                         SUM(CASE WHEN l.LoanID IS NOT NULL AND l.ReturnDate IS NULL THEN 1 ELSE 0 END) AS ActiveLoans
                  FROM Members m
                  LEFT JOIN Loans l ON l.MemberID = m.MemberID
                  GROUP BY m.MemberID, m.FullName
                  ORDER BY TotalLoans DESC, m.FullName";
            return Fill(sql);
        }

        /// <summary>The books that were borrowed most often.</summary>
        public DataTable MostBorrowedBooks(int top)
        {
            const string sql =
                @"SELECT TOP (@Top) b.Title, COUNT(*) AS TimesBorrowed
                  FROM Loans l
                  INNER JOIN Books b ON b.BookID = l.BookID
                  GROUP BY b.BookID, b.Title
                  ORDER BY TimesBorrowed DESC, b.Title";

            SqlParameter topParameter = new SqlParameter("@Top", SqlDbType.Int);
            topParameter.Value = top;
            return Fill(sql, topParameter);
        }

        /// <summary>Number of titles and copies in each category.</summary>
        public DataTable BooksByCategory()
        {
            const string sql =
                @"SELECT Category, COUNT(*) AS Titles, SUM(TotalCopies) AS Copies
                  FROM Books
                  GROUP BY Category
                  ORDER BY Category";
            return Fill(sql);
        }

        // ---------------------------------------------------------------- helpers

        private int Count(string sql)
        {
            using (SqlConnection con = Database.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>Runs a SELECT and returns the result as a DataTable (disconnected data).</summary>
        private DataTable Fill(string sql, params SqlParameter[] parameters)
        {
            DataTable table = new DataTable();

            using (SqlConnection con = Database.CreateConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(sql, con))
            {
                adapter.SelectCommand.Parameters.AddRange(parameters);
                adapter.Fill(table);     // the adapter opens and closes the connection itself
            }
            return table;
        }
    }
}
