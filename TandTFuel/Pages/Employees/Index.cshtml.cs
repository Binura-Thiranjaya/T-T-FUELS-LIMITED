using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TandTFuel.Pages.Employees;

public class Index : PageModel
{
    public List<EmployeeViewModel> Employees { get; set; } = new();

    [BindProperty]
    public EmployeeViewModel FormEmployee { get; set; } = new();

    public void OnGet()
    {
        LoadSampleData();
    }

    public IActionResult OnPostCreate()
    {
        // Simulate save - just return to page for now
        LoadSampleData();
        return Page();
    }

    private void LoadSampleData()
    {
        Employees = new List<EmployeeViewModel>
        {
            new EmployeeViewModel {
                Id = 1, Name = "Alice Johnson", Email = "alice@example.com",
                NINumber = "QQ123456C", DateJoined = new DateTime(2023, 1, 15),
                RoleName = "Manager", RateA = 12.50m, RateB = 10.00m, WeeklyHours = 40, IsActive = true
            },
            new EmployeeViewModel {
                Id = 2, Name = "Bob Smith", Email = "bob@example.com",
                NINumber = "QQ654321A", DateJoined = new DateTime(2022, 5, 10),
                RoleName = "Cashier", RateA = 11.00m, RateB = 9.50m, WeeklyHours = 32, IsActive = false
            }
        };
    }

    public class EmployeeViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string NINumber { get; set; } = "";
        public DateTime DateJoined { get; set; }

        public DateOnly DateBirth { get; set; }
        public string RoleName { get; set; } = "";
        
        public string MobileNumber { get; set; }

        public double WeeklyHours { get; set; }
        public bool IsActive { get; set; }
        public decimal RateA { get; set; }
        public decimal RateB { get; set; }
        public double HoursA { get; set; }
        public double HoursB { get; set; }

        public string UserName { get; set; }
        public string Password { get; set; }

    }
}