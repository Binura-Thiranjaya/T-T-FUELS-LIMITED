using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TandTFuel.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = "";
        
        //mobile number add

        [Required, StringLength(20)]
        public string NINumber { get; set; } = "";

        [Required, Column(TypeName = "date")]
        public DateOnly DateBirth { get; set; }

        [Required, Column(TypeName = "date")]
        public DateOnly DateJoined { get; set; }

        [Required]
        public int RoleId { get; set; }
        public Role Role { get; set; } = null!;

        [Required, Phone, StringLength(15)]
        public string MobileNumber { get; set; } = "";

        public bool IsActive { get; set; } = true;

        [Column(TypeName = "decimal(10,2)")]
        public decimal RateA { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal RateB { get; set; }

        public double HoursA { get; set; }
        public double HoursB { get; set; }

        [Required]
        public string PasswordHash { get; set; } = "";
        public DateTime? PasswordSetDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int CreatedUserId { get; set; }

        public ICollection<EmployeeStation> EmployeeStations { get; set; } = new List<EmployeeStation>();
    }
}