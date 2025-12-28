using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentCar.Api.Models;

public class MsCarImage
{
    [Key]
    public Guid ImageCarId { get; set; }

    [Required]
    public string ImageLink { get; set; } = null!;

    [ForeignKey(nameof(Car))]
    public Guid CarId { get; set; }
    public MsCar Car { get; set; } = null!;
}
