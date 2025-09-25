using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TandTFuel.Models;

public class Employee
{
    [Key] // Primary Key
    public int Id { get; set; }

    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    [StringLength(150)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "NI Number is required")]
    [StringLength(20, ErrorMessage = "NI Number must be less than 20 characters")]
    public string NINumber { get; set; } = "";

    [Required(ErrorMessage = "Date joined is required")]
    [DataType(DataType.Date)]
    public DateTime DateJoined { get; set; }

    [Required(ErrorMessage = "Date of Birth is required")]
    [DataType(DataType.Date)]
    [Column(TypeName = "date")] // ensures only date is stored in DB
    public DateOnly DateBirth { get; set; }

    // 🔹 RoleId instead of RoleName
    [Required(ErrorMessage = "Role is required")]
    public int RoleId { get; set; }

    [ForeignKey("RoleId")]
    public Role Role { get; set; } = null!; // navigation property

    [Required(ErrorMessage = "Mobile number is required")]
    [Phone(ErrorMessage = "Invalid mobile number")]
    [StringLength(15)]
    public string MobileNumber { get; set; } = "";

    [Range(0, 40, ErrorMessage = "Weekly hours must be between 0 and 40")]
    public double WeeklyHours { get; set; }

    public bool IsActive { get; set; } = true;

    [Range(0, 1000, ErrorMessage = "Rate A must be a positive value")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal RateA { get; set; }

    [Range(0, 1000, ErrorMessage = "Rate B must be a positive value")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal RateB { get; set; }

    [Range(0, 168, ErrorMessage = "Hours A must be between 0 and 168")]
    public double HoursA { get; set; }

    [Range(0, 168, ErrorMessage = "Hours B must be between 0 and 168")]
    public double HoursB { get; set; }

    [Required(ErrorMessage = "Username is required")]
    [StringLength(50, ErrorMessage = "Username cannot be longer than 50 characters")]
    public string UserName { get; set; } = "";

    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    // Auditing fields
    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public int CreatedUserId { get; set; }

    public DateTime? UpdatedAt { get; set; }

    // 🔹 Many-to-Many with Stations
    public ICollection<EmployeeStation> EmployeeStations { get; set; } = new List<EmployeeStation>();
}
