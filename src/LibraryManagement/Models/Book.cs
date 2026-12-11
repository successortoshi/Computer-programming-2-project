using System;

namespace LibraryManagement.Models
{
    /// <summary>
    /// A book title in the library.
    /// Encapsulation: the fields are private and can only be changed through
    /// properties that validate the new value.
    /// </summary>
    public class Book
    {
        private string _title;
        private string _author;
        private string _category;
        private int _totalCopies;
        private int _availableCopies;

        /// <summary>Constructor for a NEW book (not saved yet): all copies are available.</summary>
        public Book(string title, string author, string category, int totalCopies)
        {
            Title = title;
            Author = author;
            Category = category;
            TotalCopies = totalCopies;
            AvailableCopies = totalCopies;
        }

        /// <summary>Constructor for a book LOADED from the database.</summary>
        public Book(int bookId, string title, string author, string category, int totalCopies, int availableCopies)
            : this(title, author, category, totalCopies)
        {
            BookId = bookId;
            AvailableCopies = availableCopies;
        }

        /// <summary>Primary key. Read-only from outside the class.</summary>
        public int BookId { get; private set; }

        public string Title
        {
            get { return _title; }
            set { _title = Validator.RequireText(value, "Title", 150); }
        }

        public string Author
        {
            get { return _author; }
            set { _author = Validator.RequireText(value, "Author", 100); }
        }

        public string Category
        {
            get { return _category; }
            set { _category = Validator.RequireText(value, "Category", 50); }
        }

        /// <summary>
        /// Changing the total keeps the number of borrowed copies the same,
        /// so AvailableCopies is adjusted automatically.
        /// </summary>
        public int TotalCopies
        {
            get { return _totalCopies; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Total copies cannot be negative.");

                int onLoan = _totalCopies - _availableCopies;   // copies currently borrowed
                if (value < onLoan)
                    throw new ArgumentException("Total copies cannot be less than the " + onLoan + " copies currently on loan.");

                _totalCopies = value;
                _availableCopies = value - onLoan;
            }
        }

        public int AvailableCopies
        {
            get { return _availableCopies; }
            set
            {
                if (value < 0 || value > _totalCopies)
                    throw new ArgumentException("Available copies must be between 0 and total copies.");
                _availableCopies = value;
            }
        }

        public bool IsAvailable
        {
            get { return _availableCopies > 0; }
        }

        public override string ToString()
        {
            return "#" + BookId + " " + Title + " by " + Author;
        }
    }
}
