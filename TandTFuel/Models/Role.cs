using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TandTFuel.Models;

public class Role
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(10)]
    [Display(Name = "Role Code")]
    public string RoleCode { get; set; } = default!;

    [Required]
    [MaxLength(50)]
    [Display(Name = "Role Name")]
    public string RoleName { get; set; } = default!;

    public bool IsActive { get; set; } = true;

    public string? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
    
    public ICollection<Employee> Employees { get; set; }

}