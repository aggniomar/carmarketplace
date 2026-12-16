namespace CarMarketplace.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalCars { get; set; }
    public int ActiveCars { get; set; }
    public int SoldCars { get; set; }
    public int SuspendedCars { get; set; }
    public int TotalUsers { get; set; }
    
    // Recent activity or lists could go here
}
