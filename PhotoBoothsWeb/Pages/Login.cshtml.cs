using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhotoBoothsWeb.Models;
using PhotoBoothsWeb.Services;

namespace PhotoBoothsWeb.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ApiService _apiService;
        private readonly AuthenticationService _authService;

        [BindProperty]
        public LoginRequest LoginData { get; set; } = new();

        public string ErrorMessage { get; set; } = string.Empty;

        public LoginModel(ApiService apiService, AuthenticationService authService)
        {
            _apiService = apiService;
            _authService = authService;
        }

        public IActionResult OnGet()
        {
            var authData = _authService.GetAuthenticationData();
            if (authData?.User != null && !string.IsNullOrEmpty(authData.Token))
            {
                return RedirectToPage("/Index");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var response = await _apiService.PostAsync<LoginRequest, AuthResponse>("auth/login", LoginData);

                if (response != null)
                {
                    _authService.SetAuthenticationData(response);
                    return RedirectToPage("/Index");
                }
                else
                {
                    ErrorMessage = "Invalid email or password";
                    return Page();
                }
            }
            catch
            {
                ErrorMessage = "Unable to connect to server. Please try again.";
                return Page();
            }
        }
    }
}