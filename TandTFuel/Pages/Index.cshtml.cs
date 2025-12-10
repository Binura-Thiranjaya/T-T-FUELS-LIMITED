using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TandTFuel.Pages;

[Authorize]  // Protect this page
public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    public IActionResult OnGet()
    {
        // Optional: Manual check (Authorize already does it)
        if (!User.Identity.IsAuthenticated)
        {
            return RedirectToPage("/Login");
        }

        return Page();
    }
}