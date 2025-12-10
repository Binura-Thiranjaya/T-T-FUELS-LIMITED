using System.ComponentModel.DataAnnotations;

namespace TandTFuel.Models
{
    public class Station
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        [Display(Name = "Station Code")]
        public string StationCode { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Station Name")]
        public string StationName { get; set; }

        [MaxLength(200)]
        [Display(Name = "Location")]
        public string? Location { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        // Audit fields
        [Display(Name = "Created By")]
        public string? CreatedByUserId { get; set; }

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Updated At")]
        public DateTime? UpdatedAt { get; set; }

        // Navigation property for employee assignments
        public ICollection<EmployeeStation>? EmployeeStations { get; set; }
    }
}