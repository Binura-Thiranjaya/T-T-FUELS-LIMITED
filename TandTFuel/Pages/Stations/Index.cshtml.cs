using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TandTFuel.Data;
using TandTFuel.Models;

namespace TandTFuel.Pages.Stations;

public class Index : PageModel
{
    private readonly ApplicationDbContext _context;

    public Index(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Station> Stations { get; set; } = new List<Station>();

    [BindProperty]
    public Station FormStation { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public int? EditId { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        Stations = await _context.Stations.OrderBy(s => s.StationName).ToListAsync();

        if (EditId.HasValue)
        {
            var station = await _context.Stations.FindAsync(EditId.Value);
            if (station == null) return NotFound();

            FormStation = station;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostCreateOrUpdateAsync()
    {
        if (!ModelState.IsValid)
        {
            Stations = await _context.Stations.ToListAsync();
            return Page();
        }

        // Check uniqueness of StationCode excluding current record (if editing)
        bool isDuplicate = _context.Stations.Any(s => 
            s.StationCode == FormStation.StationCode && s.Id != FormStation.Id);

        if (isDuplicate)
        {
            ModelState.AddModelError("FormStation.StationCode", "This Station Code is already in use. Please choose a unique code.");
            Stations = await _context.Stations.ToListAsync();
            return Page();
        }

        if (FormStation.Id > 0)
        {
            // Update existing
            var existing = await _context.Stations.FindAsync(FormStation.Id);
            if (existing == null) return NotFound();

            existing.StationCode = FormStation.StationCode;
            existing.StationName = FormStation.StationName;
            existing.Location = FormStation.Location;
            existing.IsActive = FormStation.IsActive;
            existing.UpdatedAt = DateTime.UtcNow;

            _context.Stations.Update(existing);
        }
        else
        {
            // Create new
            FormStation.CreatedByUserId = User.Identity?.Name;
            FormStation.CreatedAt = DateTime.UtcNow;
            _context.Stations.Add(FormStation);
        }

        await _context.SaveChangesAsync();

        ModelState.Clear();
        return RedirectToPage();
    }


    // public async Task<IActionResult> OnPostDeleteAsync(int id)
    // {
    //     var station = await _context.Stations.FindAsync(id);
    //     if (station != null)
    //     {
    //         _context.Stations.Remove(station);
    //         await _context.SaveChangesAsync();
    //     }
    //     return RedirectToPage();
    // }
    public async Task<IActionResult> OnPostToggleStatusAsync(int id)
    {
        var station = await _context.Stations.FindAsync(id);
        if (station != null)
        {
            station.IsActive = !station.IsActive;
            station.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return RedirectToPage();
    }

}
