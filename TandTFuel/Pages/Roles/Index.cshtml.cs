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
        // Reload roles for UI if errors occur
        Roles = await _context.Roles.ToListAsync();

        // Validate model
        if (!ModelState.IsValid)
            //return Page();
            TempData["DevWarning"] = "ModelState invalid but continuing (dev mode)";


        // Duplicate RoleCode check (excluding same ID)
        if (await _context.Roles.AnyAsync(r => r.RoleCode == FormRole.RoleCode && r.Id != FormRole.Id))
        {
            ModelState.AddModelError("FormRole.RoleCode", "This Role Code already exists.");
            return Page();
        }

        // Duplicate RoleName check (excluding same ID)
        if (await _context.Roles.AnyAsync(r => r.RoleName == FormRole.RoleName && r.Id != FormRole.Id))
        {
            ModelState.AddModelError("FormRole.RoleName", "This Role Name already exists.");
            return Page();
        }

        if (FormRole.Id > 0)
        {
            // UPDATE existing role
            var existing = await _context.Roles.FindAsync(FormRole.Id);
            if (existing == null) return NotFound();

            existing.RoleCode = FormRole.RoleCode;
            existing.RoleName = FormRole.RoleName;
            existing.IsActive = FormRole.IsActive;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            // CREATE new role
            FormRole.CreatedByUserId = "User";
            FormRole.CreatedAt = DateTime.UtcNow;

            _context.Roles.Add(FormRole);
        }

        await _context.SaveChangesAsync();

        //TempData["Success"] = "Role saved successfully!";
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