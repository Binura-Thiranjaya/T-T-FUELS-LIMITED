using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TandTFuel.Data;
using TandTFuel.Models;

namespace TandTFuel.Pages.Employees
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public EmployeeFormVM FormEmployee { get; set; } = new();

        public List<SelectListItem> RoleList { get; set; } = new();
        public List<SelectListItem> StationList { get; set; } = new();
        public List<Employee> EmployeeList { get; set; } = new List<Employee>();

        public async Task OnGetAsync()
        {
            // Load all employees including their roles
            EmployeeList = await _context.Employees
                .Include(e => e.Role)
                .Include(e => e.EmployeeStations)
                .ThenInclude(es => es.Station)
                .OrderBy(e => e.Name)
                .ToListAsync();

            // Load roles for dropdown
            RoleList = await _context.Roles
                .Where(r => r.IsActive)
                .OrderBy(r => r.RoleName)
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.RoleName
                })
                .ToListAsync();

            // Load stations for multi-select
            StationList = await _context.Stations
                .Where(s => s.IsActive)
                .OrderBy(s => s.StationName)
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.StationName
                })
                .ToListAsync();
        }
    
        //Hash Password include the NI Number and Company Name
        public string HashPassword(string niNumber, string companyName)
        {
            // Simple hash example (not secure, for demonstration only)
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(niNumber + companyName));
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync(); // reload roles/stations
                return Page();
            }
            string password = HashPassword(FormEmployee.NINumber, "TandTFuel");
            // Map FormEmployee to Employee model
            var employee = new Employee
            {
                Name = FormEmployee.Name,
                Email = FormEmployee.Email,
                MobileNumber = FormEmployee.MobileNumber,
                NINumber = FormEmployee.NINumber,
                DateBirth = FormEmployee.DateBirth,
                DateJoined = FormEmployee.DateJoined,
                RoleId = FormEmployee.RoleId,
                RateA = FormEmployee.RateA,
                RateB = FormEmployee.RateB,
                HoursA = FormEmployee.HoursA,
                HoursB = FormEmployee.HoursB,
                IsActive = FormEmployee.IsActive,
                PasswordHash = password, // temp
                CreatedUserId = 1
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // Assign Stations (many-to-many)
            foreach (var stationId in FormEmployee.SelectedStationIds)
            {
                _context.EmployeeStations.Add(new EmployeeStation
                {
                    EmployeeId = employee.Id,
                    StationId = stationId
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}
