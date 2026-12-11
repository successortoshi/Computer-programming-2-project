using System;

namespace LibraryManagement.Models
{
    /// <summary>
    /// One borrowing record: a member borrows a book.
    /// Contains the late-fee calculation (days overdue x fine per day).
    /// </summary>
    public class Loan
    {
        /// <summary>How many days a member can keep a book.</summary>
        public const int LoanDays = 14;

        /// <summary>Fine for every late day (SAR).</summary>
        public const decimal FinePerDay = 1.00m;

        /// <summary>Constructor for a NEW loan that starts today.</summary>
        public Loan(int bookId, int memberId)
        {
            ValidateIds(bookId, memberId);
            BookId = bookId;
            MemberId = memberId;
            LoanDate = DateTime.Today;
            DueDate = LoanDate.AddDays(LoanDays);
        }

        /// <summary>Constructor for a loan LOADED from the database.</summary>
        public Loan(int loanId, int bookId, int memberId, DateTime loanDate, DateTime dueDate, DateTime? returnDate)
        {
            ValidateIds(bookId, memberId);
            if (dueDate.Date < loanDate.Date)
                throw new ArgumentException("Due date cannot be before the loan date.");

            LoanId = loanId;
            BookId = bookId;
            MemberId = memberId;
            LoanDate = loanDate.Date;
            DueDate = dueDate.Date;
            ReturnDate = returnDate;
        }

        public int LoanId { get; private set; }
        public int BookId { get; private set; }
        public int MemberId { get; private set; }
        public DateTime LoanDate { get; private set; }
        public DateTime DueDate { get; private set; }

        /// <summary>null while the book is still on loan.</summary>
        public DateTime? ReturnDate { get; private set; }

        /// <summary>Only used to display the loan (filled by a JOIN query).</summary>
        public string BookTitle { get; set; }

        /// <summary>Only used to display the loan (filled by a JOIN query).</summary>
        public string MemberName { get; set; }

        public bool IsReturned
        {
            get { return ReturnDate.HasValue; }
        }

        /// <summary>Marks the loan as returned. A loan can only be returned once.</summary>
        public void MarkReturned(DateTime returnDate)
        {
            if (IsReturned)
                throw new InvalidOperationException("This loan was already returned.");
            if (returnDate.Date < LoanDate)
                throw new ArgumentException("Return date cannot be before the loan date.");

            ReturnDate = returnDate.Date;
        }

        /// <summary>
        /// Number of late days. If the book was returned, the return date is used;
        /// otherwise the "asOf" date (normally today).
        /// </summary>
        public int DaysOverdue(DateTime asOf)
        {
            DateTime end = ReturnDate.HasValue ? ReturnDate.Value : asOf.Date;
            int late = (end - DueDate).Days;
            return late > 0 ? late : 0;
        }

        /// <summary>Fine = late days x FinePerDay.</summary>
        public decimal CalculateFine(DateTime asOf)
        {
            return DaysOverdue(asOf) * FinePerDay;
        }

        private static void ValidateIds(int bookId, int memberId)
        {
            if (bookId <= 0)
                throw new ArgumentException("Book ID must be a positive number.");
            if (memberId <= 0)
                throw new ArgumentException("Member ID must be a positive number.");
        }
    }
}
