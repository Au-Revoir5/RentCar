using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentCar.Api.Models;

public class TrMaintenance
{
    [Key]
    public Guid MaintenanceId { get; set; }

    public DateTime MaintenanceDate { get; set; }

    [MaxLength(4000)]
    public string Description { get; set; } = null!;

    public decimal Cost { get; set; }

    [ForeignKey(nameof(Car))]
    public Guid CarId { get; set; }
    public MsCar Car { get; set; } = null!;

    [ForeignKey(nameof(Employee))]
    public Guid EmployeeId { get; set; }
    public MsEmployee Employee { get; set; } = null!;
}
