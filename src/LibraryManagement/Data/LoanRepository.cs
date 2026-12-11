using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryManagement.Models;

namespace LibraryManagement.Data
{
    /// <summary>
    /// SQL for the Loans table. Borrowing and returning change TWO tables
    /// (Loans and Books), so they use a transaction: either both changes
    /// are saved (Commit) or none of them (Rollback).
    /// </summary>
    internal class LoanRepository
    {
        // JOIN: a loan together with the book title and the member name
        private const string SelectLoans =
            @"SELECT l.LoanID, l.BookID, l.MemberID, l.LoanDate, l.DueDate, l.ReturnDate, b.Title, m.FullName
              FROM Loans l
              INNER JOIN Books b ON b.BookID = l.BookID
              INNER JOIN Members m ON m.MemberID = l.MemberID";

        // ---------------------------------------------------------------- SELECT

        /// <summary>Loans that are not returned yet (oldest due date first).</summary>
        public List<Loan> GetActiveLoans()
        {
            return Query(SelectLoans + " WHERE l.ReturnDate IS NULL ORDER BY l.DueDate, l.LoanID");
        }

        /// <summary>Complete loan history (newest first).</summary>
        public List<Loan> GetAllLoans()
        {
            return Query(SelectLoans + " ORDER BY l.LoanID DESC");
        }

        // ---------------------------------------------------------------- INSERT (borrow)

        /// <summary>
        /// Borrow a book: (1) decrease the available copies, (2) insert the loan row.
        /// Returns the new LoanID.
        /// </summary>
        public int Borrow(Loan loan)
        {
            using (SqlConnection con = Database.CreateConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        // The WHERE ... AvailableCopies > 0 makes sure we never go below zero
                        const string updateSql =
                            "UPDATE Books SET AvailableCopies = AvailableCopies - 1 WHERE BookID = @BookID AND AvailableCopies > 0";
                        using (SqlCommand cmd = new SqlCommand(updateSql, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@BookID", loan.BookId);
                            if (cmd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("No copy of this book is available right now.");
                        }

                        const string insertSql =
                            @"INSERT INTO Loans (BookID, MemberID, LoanDate, DueDate)
                              VALUES (@BookID, @MemberID, @LoanDate, @DueDate);
                              SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        int newId;
                        using (SqlCommand cmd = new SqlCommand(insertSql, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@BookID", loan.BookId);
                            cmd.Parameters.AddWithValue("@MemberID", loan.MemberId);
                            cmd.Parameters.AddWithValue("@LoanDate", loan.LoanDate);
                            cmd.Parameters.AddWithValue("@DueDate", loan.DueDate);
                            newId = (int)cmd.ExecuteScalar();
                        }

                        tx.Commit();
                        return newId;
                    }
                    catch
                    {
                        tx.Rollback();   // undo everything done inside this transaction
                        throw;           // let the menu show the error
                    }
                }
            }
        }

        // ---------------------------------------------------------------- UPDATE (return)

        /// <summary>
        /// Return a book: (1) set the return date, (2) increase the available copies.
        /// Returns the loan so the caller can show the late fine.
        /// </summary>
        public Loan ReturnBook(int loanId)
        {
            using (SqlConnection con = Database.CreateConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        Loan loan = ReadLoan(loanId, con, tx);
                        if (loan == null)
                            throw new InvalidOperationException("Loan #" + loanId + " was not found.");

                        loan.MarkReturned(DateTime.Today);   // throws if it was already returned

                        const string loanSql =
                            "UPDATE Loans SET ReturnDate = @ReturnDate WHERE LoanID = @LoanID AND ReturnDate IS NULL";
                        using (SqlCommand cmd = new SqlCommand(loanSql, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@ReturnDate", loan.ReturnDate.Value);
                            cmd.Parameters.AddWithValue("@LoanID", loanId);
                            if (cmd.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("This loan was already returned.");
                        }

                        const string bookSql =
                            "UPDATE Books SET AvailableCopies = AvailableCopies + 1 WHERE BookID = @BookID";
                        using (SqlCommand cmd = new SqlCommand(bookSql, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@BookID", loan.BookId);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return loan;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // ---------------------------------------------------------------- helpers

        private List<Loan> Query(string sql)
        {
            List<Loan> loans = new List<Loan>();

            using (SqlConnection con = Database.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        loans.Add(ReadLoan(reader));
                }
            }
            return loans;
        }

        /// <summary>Reads one loan inside a transaction. Returns null if it does not exist.</summary>
        private static Loan ReadLoan(int loanId, SqlConnection con, SqlTransaction tx)
        {
            using (SqlCommand cmd = new SqlCommand(SelectLoans + " WHERE l.LoanID = @LoanID", con, tx))
            {
                cmd.Parameters.AddWithValue("@LoanID", loanId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? ReadLoan(reader) : null;
                }
            }
        }

        private static Loan ReadLoan(SqlDataReader reader)
        {
            Loan loan = new Loan(
                reader.GetInt32(0),                                          // LoanID
                reader.GetInt32(1),                                          // BookID
                reader.GetInt32(2),                                          // MemberID
                reader.GetDateTime(3),                                       // LoanDate
                reader.GetDateTime(4),                                       // DueDate
                reader.IsDBNull(5) ? (DateTime?)null : reader.GetDateTime(5)); // ReturnDate (NULL = not returned)

            loan.BookTitle = reader.GetString(6);
            loan.MemberName = reader.GetString(7);
            return loan;
        }
    }
}
