using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhotoBoothsWeb.Services;

namespace PhotoBoothsWeb.Pages
{
    public class LogoutModel : PageModel
    {
        private readonly AuthenticationService _authService;

        public LogoutModel(AuthenticationService authService)
        {
            _authService = authService;
        }

        public IActionResult OnGet()
        {
            _authService.ClearAuthenticationData();
            return RedirectToPage("/Login");
        }
    }
}