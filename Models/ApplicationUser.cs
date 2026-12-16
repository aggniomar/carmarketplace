using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace CarMarketplace.Models;

public class ApplicationUser : IdentityUser
{
    [Display(Name = "Full Name")]
    public string? FullName { get; set; }

    [Display(Name = "Phone Number")]
    public override string? PhoneNumber { get; set; }

    public string? City { get; set; }

    public string? ProfilePicture { get; set; }

    // Navigation property
    public virtual ICollection<Car> CarsForSale { get; set; } = new List<Car>();
    
    public virtual ICollection<Car> CarsPurchased { get; set; } = new List<Car>();
}
