using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhotoBoothsWeb.Models;
using PhotoBoothsWeb.Services;
using System.Text.Json;

namespace PhotoBoothsWeb.Pages
{
    public abstract class BaseAuthenticatedPage : PageModel
    {
        protected readonly ApiService? _apiService;
        protected readonly AuthenticationService? _authService;

        public UserDto? CurrentUser { get; protected set; }
        public bool IsLoggedIn { get; protected set; }
        public bool IsAdmin => CurrentUser?.Roles?.Contains("ADMINISTRATOR") ?? false;

        protected BaseAuthenticatedPage()
        {
        }

        protected BaseAuthenticatedPage(ApiService apiService, AuthenticationService authService)
        {
            _apiService = apiService;
            _authService = authService;
        }

        public virtual async Task<IActionResult> OnGetAsync()
        {
            if (!CheckAuthentication())
            {
                return RedirectToPage("/Login");
            }
            await OnGetAuthenticatedAsync();
            return Page();
        }

        public virtual async Task<IActionResult> OnPostAsync()
        {
            if (!CheckAuthentication())
            {
                return RedirectToPage("/Login");
            }
            return await OnPostAuthenticatedAsync();
        }

        protected virtual Task OnGetAuthenticatedAsync()
        {
            return Task.CompletedTask;
        }

        protected virtual Task<IActionResult> OnPostAuthenticatedAsync()
        {
            return Task.FromResult<IActionResult>(Page());
        }

        protected bool CheckAuthentication()
        {
            if (_authService == null)
            {
                return CheckAuthenticationFallback();
            }

            var authData = _authService.GetAuthenticationData();
            if (authData?.User != null && !string.IsNullOrEmpty(authData.Token))
            {
                CurrentUser = authData.User;
                IsLoggedIn = true;
                return true;
            }

            IsLoggedIn = false;
            return false;
        }

        private bool CheckAuthenticationFallback()
        {
            var userDataJson = HttpContext.Session.GetString("UserData");
            var authToken = HttpContext.Session.GetString("AuthToken");

            if (!string.IsNullOrEmpty(userDataJson) && !string.IsNullOrEmpty(authToken))
            {
                try
                {
                    CurrentUser = JsonSerializer.Deserialize<UserDto>(userDataJson);
                    IsLoggedIn = true;
                    return true;
                }
                catch
                {
                    HttpContext.Session.Clear();
                    IsLoggedIn = false;
                    return false;
                }
            }

            IsLoggedIn = false;
            return false;
        }
    }
}