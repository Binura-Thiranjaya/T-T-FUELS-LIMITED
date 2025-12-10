using System.ComponentModel.DataAnnotations;

namespace TandTFuel.Models
{
    public class EmployeeFormVM
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = "";

        [Required, StringLength(20)]
        public string NINumber { get; set; } = "";
        
        [Required, Phone, StringLength(15)]
        public string MobileNumber { get; set; } = "";

        [Required]
        public DateOnly DateBirth { get; set; }

        [Required]
        public DateOnly DateJoined { get; set; }

        [Required]
        public int RoleId { get; set; }

        public bool IsActive { get; set; } = true;

        public decimal RateA { get; set; }
        public decimal RateB { get; set; }

        public double HoursA { get; set; }
        public double HoursB { get; set; }

        public List<int> SelectedStationIds { get; set; } = new List<int>();
    }
}