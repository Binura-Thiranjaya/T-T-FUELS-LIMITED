using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TandTFuel.Models
{
    public class EmployeeStation
    {
        [Required]
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        [Required]
        public int StationId { get; set; }
        public Station Station { get; set; } = null!;
    }
}