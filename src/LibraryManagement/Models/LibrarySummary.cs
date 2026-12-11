namespace LibraryManagement.Models
{
    /// <summary>
    /// Numbers shown on the statistics screen.
    /// The two computed properties at the bottom are the statistics calculated in C#.
    /// </summary>
    public class LibrarySummary
    {
        public int TotalTitles { get; set; }
        public int TotalCopies { get; set; }
        public int TotalMembers { get; set; }
        public int TotalLoans { get; set; }
        public int ActiveLoans { get; set; }
        public int OverdueLoans { get; set; }
        public decimal OutstandingFines { get; set; }

        /// <summary>Average number of loans per member.</summary>
        public double AverageLoansPerMember
        {
            get { return TotalMembers == 0 ? 0 : (double)TotalLoans / TotalMembers; }
        }

        /// <summary>Percentage of all copies that are currently borrowed.</summary>
        public double UtilizationPercent
        {
            get { return TotalCopies == 0 ? 0 : ActiveLoans * 100.0 / TotalCopies; }
        }
    }
}
