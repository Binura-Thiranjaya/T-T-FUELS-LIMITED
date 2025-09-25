using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TandTFuel.Data;
using TandTFuel.Models;

namespace TandTFuel.Pages.Roles;

public class Index : PageModel
{
    private readonly ApplicationDbContext _context;

    public Index(ApplicationDbContext context)
    {
        _context = context;

    }

    public List<Role> Roles { get; set; } = new();

    [BindProperty]
    public Role FormRole { get; set; } = new();

    public async Task OnGetAsync()
    {
        Roles = await _context.Roles
            .OrderBy(r => r.RoleName)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostCreateOrUpdateAsync()
    {
        // Reload role list in case of error
        Roles = await _context.Roles.ToListAsync();

        if (!ModelState.IsValid)
            return Page();

        // Check for duplicate RoleCode (excluding current)
        if (_context.Roles.Any(r => r.RoleCode == FormRole.RoleCode && r.Id != FormRole.Id))
        {
            ModelState.AddModelError("FormRole.RoleCode", "This Role Code already exists.");
            return Page();
        }

        // Check for duplicate RoleName (excluding current)
        if (_context.Roles.Any(r => r.RoleName == FormRole.RoleName && r.Id != FormRole.Id))
        {
            ModelState.AddModelError("FormRole.RoleName", "This Role Name already exists.");
            return Page();
        }

        if (FormRole.Id > 0)
        {
            // Update existing role
            var existing = await _context.Roles.FindAsync(FormRole.Id);
            if (existing == null) return NotFound();

            existing.RoleCode = FormRole.RoleCode;
            existing.RoleName = FormRole.RoleName;
            existing.IsActive = FormRole.IsActive;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            // Create new role
            FormRole.CreatedByUserId = User.Identity?.Name ?? "system";
            FormRole.CreatedAt = DateTime.UtcNow;

            _context.Roles.Add(FormRole);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> OnPostEditAsync(int id)
    {
        var role = await _context.Roles.FindAsync(id);
        if (role == null) return NotFound();

        Roles = await _context.Roles.ToListAsync();
        FormRole = role;
        return Page();
    }

    public async Task<IActionResult> OnPostToggleActiveAsync(int id)
    {
        var role = await _context.Roles.FindAsync(id);
        if (role == null) return NotFound();

        role.IsActive = !role.IsActive;
        role.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return RedirectToPage();
    }
}