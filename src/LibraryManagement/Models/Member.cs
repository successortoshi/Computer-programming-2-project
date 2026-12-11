using System;

namespace LibraryManagement.Models
{
    /// <summary>
    /// A library member. Fields are private; properties validate the data.
    /// </summary>
    public class Member
    {
        private string _fullName;
        private string _phone;

        /// <summary>Constructor for a NEW member (joins today).</summary>
        public Member(string fullName, string phone)
        {
            FullName = fullName;
            Phone = phone;
            JoinDate = DateTime.Today;
        }

        /// <summary>Constructor for a member LOADED from the database.</summary>
        public Member(int memberId, string fullName, string phone, DateTime joinDate)
            : this(fullName, phone)
        {
            MemberId = memberId;
            JoinDate = joinDate;
        }

        public int MemberId { get; private set; }

        public DateTime JoinDate { get; private set; }

        public string FullName
        {
            get { return _fullName; }
            set { _fullName = Validator.RequireText(value, "Full name", 100); }
        }

        /// <summary>Optional. Only digits, +, - and spaces are allowed (max 20 characters).</summary>
        public string Phone
        {
            get { return _phone; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _phone = null;
                    return;
                }

                string text = value.Trim();
                if (text.Length > 20)
                    throw new ArgumentException("Phone cannot be longer than 20 characters.");

                foreach (char c in text)
                {
                    if (!char.IsDigit(c) && c != '+' && c != '-' && c != ' ')
                        throw new ArgumentException("Phone can only contain digits, +, - and spaces.");
                }
                _phone = text;
            }
        }

        public override string ToString()
        {
            return "#" + MemberId + " " + FullName;
        }
    }
}
