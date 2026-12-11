using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.UI
{
    /// <summary>
    /// The console menus. Every action runs inside Safe(...), which catches
    /// errors (try-catch) so the program never crashes on bad input or a database problem.
    /// </summary>
    internal class LibraryMenu
    {
        private readonly BookRepository _books = new BookRepository();
        private readonly MemberRepository _members = new MemberRepository();
        private readonly LoanRepository _loans = new LoanRepository();
        private readonly ReportRepository _reports = new ReportRepository();

        // ================================================================ main menu

        public void Run()
        {
            bool running = true;
            while (running)
            {
                ConsoleHelper.Header("LIBRARY MANAGEMENT SYSTEM");
                Console.WriteLine("  1. Books");
                Console.WriteLine("  2. Members");
                Console.WriteLine("  3. Loans (borrow / return)");
                Console.WriteLine("  4. Statistics and reports");
                Console.WriteLine("  0. Exit");
                Console.WriteLine();

                switch (ConsoleHelper.ReadLine("Choose: "))
                {
                    case "1": BooksMenu(); break;
                    case "2": MembersMenu(); break;
                    case "3": LoansMenu(); break;
                    case "4": Safe(ShowStatistics); break;
                    case "0": running = false; break;
                    default: InvalidChoice(); break;
                }
            }
            Console.WriteLine("Goodbye!");
        }

        /// <summary>Runs one action and catches every kind of error.</summary>
        private static void Safe(Action action)
        {
            try
            {
                action();
            }
            catch (ArgumentException ex)           // thrown by the model classes (validation)
            {
                ConsoleHelper.Error("Invalid data: " + ex.Message);
            }
            catch (InvalidOperationException ex)   // business rules (no copies left, already returned...)
            {
                ConsoleHelper.Error(ex.Message);
            }
            catch (SqlException ex)                // anything that goes wrong in SQL Server
            {
                ConsoleHelper.Error(ConsoleHelper.DescribeSqlError(ex));
            }
            catch (Exception ex)                   // anything else
            {
                ConsoleHelper.Error("Unexpected error: " + ex.Message);
            }

            ConsoleHelper.Pause();
        }

        private static void InvalidChoice()
        {
            ConsoleHelper.Warn("Invalid choice.");
            ConsoleHelper.Pause();
        }

        // ================================================================ books

        private void BooksMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleHelper.Header("BOOKS");
                Console.WriteLine("  1. List all books");
                Console.WriteLine("  2. Search books");
                Console.WriteLine("  3. Add a book");
                Console.WriteLine("  4. Update a book");
                Console.WriteLine("  5. Delete a book");
                Console.WriteLine("  0. Back");
                Console.WriteLine();

                switch (ConsoleHelper.ReadLine("Choose: "))
                {
                    case "1": Safe(ListBooks); break;
                    case "2": Safe(SearchBooks); break;
                    case "3": Safe(AddBook); break;
                    case "4": Safe(UpdateBook); break;
                    case "5": Safe(DeleteBook); break;
                    case "0": back = true; break;
                    default: InvalidChoice(); break;
                }
            }
        }

        private void ListBooks()
        {
            PrintBooks(_books.GetAll());
        }

        private void SearchBooks()
        {
            string keyword = ConsoleHelper.ReadRequired("Search for (title, author or category): ");
            PrintBooks(_books.Search(keyword));
        }

        private void AddBook()
        {
            string title = ConsoleHelper.ReadRequired("Title: ");
            string author = ConsoleHelper.ReadRequired("Author: ");
            string category = ConsoleHelper.ReadRequired("Category: ");
            int copies = ConsoleHelper.ReadInt("Number of copies: ", 0, 1000);

            Book book = new Book(title, author, category, copies);   // validates the values
            int newId = _books.Add(book);                            // INSERT
            ConsoleHelper.Success("Book added with ID " + newId + ".");
        }

        private void UpdateBook()
        {
            int id = ConsoleHelper.ReadId("ID of the book to update: ");
            Book book = _books.GetById(id);
            if (book == null)
            {
                ConsoleHelper.Warn("No book with ID " + id + ".");
                return;
            }

            Console.WriteLine("Press Enter to keep the current value.");
            book.Title = ConsoleHelper.ReadOptional("Title", book.Title);
            book.Author = ConsoleHelper.ReadOptional("Author", book.Author);
            book.Category = ConsoleHelper.ReadOptional("Category", book.Category);
            book.TotalCopies = ConsoleHelper.ReadOptionalInt("Total copies", book.TotalCopies, 0, 1000);

            if (_books.Update(book))                                 // UPDATE
                ConsoleHelper.Success("Book updated.");
            else
                ConsoleHelper.Warn("Nothing was updated.");
        }

        private void DeleteBook()
        {
            int id = ConsoleHelper.ReadId("ID of the book to delete: ");
            Book book = _books.GetById(id);
            if (book == null)
            {
                ConsoleHelper.Warn("No book with ID " + id + ".");
                return;
            }

            if (!ConsoleHelper.Confirm("Delete \"" + book.Title + "\"?"))
            {
                Console.WriteLine("Cancelled.");
                return;
            }

            if (_books.Delete(id))                                   // DELETE
                ConsoleHelper.Success("Book deleted.");
            else
                ConsoleHelper.Warn("Nothing was deleted.");
        }

        private static void PrintBooks(List<Book> books)
        {
            if (books.Count == 0)
            {
                ConsoleHelper.Warn("No books found.");
                return;
            }

            string format = "{0,-5}{1,-34}{2,-24}{3,-24}{4,6}{5,7}";
            Console.WriteLine(format, "ID", "Title", "Author", "Category", "Total", "Avail");
            Console.WriteLine(new string('-', 100));
            foreach (Book b in books)
            {
                Console.WriteLine(format, b.BookId,
                    ConsoleHelper.Truncate(b.Title, 32),
                    ConsoleHelper.Truncate(b.Author, 22),
                    ConsoleHelper.Truncate(b.Category, 22),
                    b.TotalCopies, b.AvailableCopies);
            }
            Console.WriteLine(books.Count + " book(s).");
        }

        // ================================================================ members

        private void MembersMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleHelper.Header("MEMBERS");
                Console.WriteLine("  1. List all members");
                Console.WriteLine("  2. Search members");
                Console.WriteLine("  3. Add a member");
                Console.WriteLine("  4. Update a member");
                Console.WriteLine("  5. Delete a member");
                Console.WriteLine("  0. Back");
                Console.WriteLine();

                switch (ConsoleHelper.ReadLine("Choose: "))
                {
                    case "1": Safe(ListMembers); break;
                    case "2": Safe(SearchMembers); break;
                    case "3": Safe(AddMember); break;
                    case "4": Safe(UpdateMember); break;
                    case "5": Safe(DeleteMember); break;
                    case "0": back = true; break;
                    default: InvalidChoice(); break;
                }
            }
        }

        private void ListMembers()
        {
            PrintMembers(_members.GetAll());
        }

        private void SearchMembers()
        {
            string keyword = ConsoleHelper.ReadRequired("Search for (name or phone): ");
            PrintMembers(_members.Search(keyword));
        }

        private void AddMember()
        {
            string name = ConsoleHelper.ReadRequired("Full name: ");
            string phone = ConsoleHelper.ReadLine("Phone (optional): ");

            Member member = new Member(name, phone);                 // validates the values
            int newId = _members.Add(member);                        // INSERT
            ConsoleHelper.Success("Member added with ID " + newId + ".");
        }

        private void UpdateMember()
        {
            int id = ConsoleHelper.ReadId("ID of the member to update: ");
            Member member = _members.GetById(id);
            if (member == null)
            {
                ConsoleHelper.Warn("No member with ID " + id + ".");
                return;
            }

            Console.WriteLine("Press Enter to keep the current value.");
            member.FullName = ConsoleHelper.ReadOptional("Full name", member.FullName);
            member.Phone = ConsoleHelper.ReadOptional("Phone", member.Phone ?? "");

            if (_members.Update(member))                             // UPDATE
                ConsoleHelper.Success("Member updated.");
            else
                ConsoleHelper.Warn("Nothing was updated.");
        }

        private void DeleteMember()
        {
            int id = ConsoleHelper.ReadId("ID of the member to delete: ");
            Member member = _members.GetById(id);
            if (member == null)
            {
                ConsoleHelper.Warn("No member with ID " + id + ".");
                return;
            }

            if (!ConsoleHelper.Confirm("Delete \"" + member.FullName + "\"?"))
            {
                Console.WriteLine("Cancelled.");
                return;
            }

            if (_members.Delete(id))                                 // DELETE
                ConsoleHelper.Success("Member deleted.");
            else
                ConsoleHelper.Warn("Nothing was deleted.");
        }

        private static void PrintMembers(List<Member> members)
        {
            if (members.Count == 0)
            {
                ConsoleHelper.Warn("No members found.");
                return;
            }

            string format = "{0,-5}{1,-32}{2,-18}{3,-12}";
            Console.WriteLine(format, "ID", "Name", "Phone", "Joined");
            Console.WriteLine(new string('-', 67));
            foreach (Member m in members)
            {
                Console.WriteLine(format, m.MemberId,
                    ConsoleHelper.Truncate(m.FullName, 30),
                    m.Phone ?? "-",
                    ConsoleHelper.FormatDate(m.JoinDate));
            }
            Console.WriteLine(members.Count + " member(s).");
        }

        // ================================================================ loans

        private void LoansMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleHelper.Header("LOANS");
                Console.WriteLine("  1. Borrow a book");
                Console.WriteLine("  2. Return a book");
                Console.WriteLine("  3. Books currently on loan (with late fines)");
                Console.WriteLine("  4. Full loan history");
                Console.WriteLine("  0. Back");
                Console.WriteLine();

                switch (ConsoleHelper.ReadLine("Choose: "))
                {
                    case "1": Safe(BorrowBook); break;
                    case "2": Safe(ReturnBook); break;
                    case "3": Safe(ShowActiveLoans); break;
                    case "4": Safe(ShowLoanHistory); break;
                    case "0": back = true; break;
                    default: InvalidChoice(); break;
                }
            }
        }

        private void BorrowBook()
        {
            int bookId = ConsoleHelper.ReadId("Book ID: ");
            Book book = _books.GetById(bookId);
            if (book == null)
            {
                ConsoleHelper.Warn("No book with ID " + bookId + ".");
                return;
            }
            if (!book.IsAvailable)
            {
                ConsoleHelper.Warn("\"" + book.Title + "\" has no available copies right now.");
                return;
            }

            int memberId = ConsoleHelper.ReadId("Member ID: ");
            Member member = _members.GetById(memberId);
            if (member == null)
            {
                ConsoleHelper.Warn("No member with ID " + memberId + ".");
                return;
            }

            Loan loan = new Loan(bookId, memberId);                  // due date = today + 14 days
            int loanId = _loans.Borrow(loan);                        // INSERT + UPDATE in one transaction

            ConsoleHelper.Success("Loan #" + loanId + ": \"" + book.Title + "\" borrowed by " + member.FullName + ".");
            Console.WriteLine("Due date: " + ConsoleHelper.FormatDate(loan.DueDate) +
                              "  (fine: " + Loan.FinePerDay.ToString("0.00") + " SAR per late day)");
        }

        private void ReturnBook()
        {
            List<Loan> active = _loans.GetActiveLoans();
            PrintLoans(active);
            if (active.Count == 0)
                return;

            Console.WriteLine();
            int loanId = ConsoleHelper.ReadId("Loan ID to return: ");
            Loan returned = _loans.ReturnBook(loanId);               // UPDATE + UPDATE in one transaction

            ConsoleHelper.Success("\"" + returned.BookTitle + "\" returned by " + returned.MemberName + ".");

            int lateDays = returned.DaysOverdue(DateTime.Today);
            if (lateDays > 0)
                ConsoleHelper.Warn("Returned " + lateDays + " day(s) late. Fine to pay: " +
                                   returned.CalculateFine(DateTime.Today).ToString("0.00") + " SAR");
            else
                Console.WriteLine("Returned on time. No fine.");
        }

        private void ShowActiveLoans()
        {
            List<Loan> active = _loans.GetActiveLoans();
            PrintLoans(active);

            decimal totalFines = 0;
            foreach (Loan loan in active)
                totalFines += loan.CalculateFine(DateTime.Today);

            if (active.Count > 0)
                Console.WriteLine("Total fines at the moment: " + totalFines.ToString("0.00") + " SAR");
        }

        private void ShowLoanHistory()
        {
            PrintLoans(_loans.GetAllLoans());
        }

        private static void PrintLoans(List<Loan> loans)
        {
            if (loans.Count == 0)
            {
                ConsoleHelper.Warn("No loans found.");
                return;
            }

            string format = "{0,-6}{1,-28}{2,-20}{3,-12}{4,-12}{5,-12}{6,5}{7,8}";
            Console.WriteLine(format, "ID", "Book", "Member", "Loaned", "Due", "Returned", "Late", "Fine");
            Console.WriteLine(new string('-', 103));
            foreach (Loan l in loans)
            {
                Console.WriteLine(format, l.LoanId,
                    ConsoleHelper.Truncate(l.BookTitle, 26),
                    ConsoleHelper.Truncate(l.MemberName, 18),
                    ConsoleHelper.FormatDate(l.LoanDate),
                    ConsoleHelper.FormatDate(l.DueDate),
                    ConsoleHelper.FormatDate(l.ReturnDate),
                    l.DaysOverdue(DateTime.Today),
                    l.CalculateFine(DateTime.Today).ToString("0.00"));
            }
            Console.WriteLine(loans.Count + " loan(s).");
        }

        // ================================================================ statistics

        private void ShowStatistics()
        {
            LibrarySummary s = _reports.GetSummary();

            ConsoleHelper.Header("STATISTICS AND REPORTS");
            PrintLine("Book titles", s.TotalTitles.ToString());
            PrintLine("Total copies", s.TotalCopies.ToString());
            PrintLine("Members", s.TotalMembers.ToString());
            PrintLine("Loans (all time)", s.TotalLoans.ToString());
            PrintLine("Books on loan now", s.ActiveLoans.ToString());
            PrintLine("Overdue loans", s.OverdueLoans.ToString());
            PrintLine("Outstanding fines", s.OutstandingFines.ToString("0.00") + " SAR");
            PrintLine("Average loans per member", s.AverageLoansPerMember.ToString("0.00"));
            PrintLine("Copies currently borrowed", s.UtilizationPercent.ToString("0.0") + " %");

            Console.WriteLine();
            Console.WriteLine("Loans per member");
            ConsoleHelper.PrintTable(_reports.LoansPerMember());

            Console.WriteLine();
            Console.WriteLine("Most borrowed books (top 5)");
            ConsoleHelper.PrintTable(_reports.MostBorrowedBooks(5));

            Console.WriteLine();
            Console.WriteLine("Books by category");
            ConsoleHelper.PrintTable(_reports.BooksByCategory());
        }

        private static void PrintLine(string label, string value)
        {
            Console.WriteLine("{0,-28}{1}", label, value);
        }
    }
}
