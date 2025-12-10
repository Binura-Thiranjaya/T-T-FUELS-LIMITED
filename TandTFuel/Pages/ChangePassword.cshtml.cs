using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using TandTFuel.Data;
using TandTFuel.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;

namespace TandTFuel.Pages
{
    [Authorize]
    public class ChangePasswordModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public ChangePasswordModel(ApplicationDbContext context) => _context = context;

        [BindProperty, Required, DataType(DataType.Password)]
        public string NewPassword { get; set; } = "";

        [BindProperty, Required, DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = "";

        public string Email { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        public void OnGet()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var user = _context.Employees.FirstOrDefault(e => e.Id == userId);
            if (user != null) Email = user.Email;
        }

        public string HashPassword(string password)
            => Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var user = _context.Employees.FirstOrDefault(e => e.Id == userId);
            if (user == null)
            {
                ErrorMessage = "User not found.";
                return Page();
            }

            user.PasswordHash = HashPassword(NewPassword);
            user.PasswordSetDate = DateTime.UtcNow;

            _context.Employees.Update(user);
            await _context.SaveChangesAsync();

            // Refresh claims
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim("Email", user.Email),
                new Claim("RoleId", user.RoleId.ToString())
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            return RedirectToPage("/Index"); // ✅ Dashboard after change
        }
    }
}
