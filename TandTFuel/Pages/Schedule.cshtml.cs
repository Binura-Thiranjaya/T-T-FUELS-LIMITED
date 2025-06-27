using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TandTFuel.Pages;

public class Schedule : PageModel
{
    public List<ScheduleItem> Schedules { get; set; } = new List<ScheduleItem>();

    public void OnGet()
    {
        // For now, use sample hardcoded data
        Schedules = new List<ScheduleItem>
        {
            new ScheduleItem { Id = 1, Date = DateTime.Today, Employee = "John Smith", StartTime = "08:00", EndTime = "16:00", Role = "Fuel Attendant" },
            new ScheduleItem { Id = 2, Date = DateTime.Today.AddDays(1), Employee = "Emily White", StartTime = "10:00", EndTime = "18:00", Role = "Cashier" }
        };
    }

    public class ScheduleItem
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Employee { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Role { get; set; }
    }
}