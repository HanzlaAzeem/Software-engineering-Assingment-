namespace BookNest.Models.ViewModels;

/// <summary>At-a-glance totals for the librarian dashboard (US-11).</summary>
public class DashboardVm
{
    public int TotalBooks { get; set; }
    public int TotalMembers { get; set; }
    public int ActiveLoans { get; set; }
    public int OverdueLoans { get; set; }
}

/// <summary>One row of the most-borrowed report (US-10).</summary>
public class MostBorrowedRow
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int TimesBorrowed { get; set; }
}
