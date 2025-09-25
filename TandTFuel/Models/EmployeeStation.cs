using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TandTFuel.Models;

public class EmployeeStation
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [Display(Name = "Employee")]
    public int EmployeeId { get; set; }

    [Required]
    [Display(Name = "Station")]
    public int StationId { get; set; }

    [ForeignKey("EmployeeId")]
    public Employee? Employee { get; set; }

    [ForeignKey("StationId")]
    public Station? Station { get; set; }
}