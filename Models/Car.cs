using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CarMarketplace.Models.Enums;
using CarMarketplace.Models.Validation;

namespace CarMarketplace.Models;

public class Car
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Make")]
    public string Make { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Model")]
    public string Model { get; set; } = string.Empty;

    [CarYear]
    [Display(Name = "Year")]
    public int Year { get; set; }

    [Required]
    [DataType(DataType.Currency)]
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Price { get; set; }

    public int? Mileage { get; set; }

    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    public string? Location { get; set; }

    public CarStatus Status { get; set; } = CarStatus.Active;

    public bool IsFeatured { get; set; }

    [Display(Name = "Date Listed")]
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

    [Required]
    public string SellerId { get; set; } = string.Empty;

    [ForeignKey("SellerId")]
    public virtual ApplicationUser? Seller { get; set; }

    // Purchase tracking
    public string? BuyerId { get; set; }

    [ForeignKey("BuyerId")]
    public virtual ApplicationUser? Buyer { get; set; }

    [Display(Name = "Date Sold")]
    public DateTime? SoldDate { get; set; }

    public virtual ICollection<CarImage> Images { get; set; } = new List<CarImage>();
}
