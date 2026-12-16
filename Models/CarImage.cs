using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarMarketplace.Models;

public class CarImage
{
    public int Id { get; set; }

    [Required]
    public string ImageUrl { get; set; } = string.Empty;

    public int CarId { get; set; }

    [ForeignKey("CarId")]
    public virtual Car Car { get; set; } = null!;

    public bool IsMainImage { get; set; }
}
