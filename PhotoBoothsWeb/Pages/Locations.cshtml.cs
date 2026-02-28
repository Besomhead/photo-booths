using Microsoft.AspNetCore.Mvc;
using PhotoBoothsWeb.Models;
using PhotoBoothsWeb.Services;

namespace PhotoBoothsWeb.Pages
{
    public class LocationsModel : BaseAuthenticatedPage
    {
        private readonly ILogger<LocationsModel> _logger;

        public List<LocationDto> Locations { get; set; } = new();
        public CreateLocationRequest? CreateRequest { get; set; }
        public UpdateLocationRequest? UpdateRequest { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;

        public LocationsModel(ApiService apiService, AuthenticationService authService, ILogger<LocationsModel> logger) : base(apiService, authService)
        {
            _logger = logger;
        }

        protected override async Task OnGetAuthenticatedAsync()
        {
            CreateRequest = new CreateLocationRequest();
            UpdateRequest = new UpdateLocationRequest();
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnPostCreateAsync([FromForm] CreateLocationRequest createRequest)
        {
            if (!CheckAuthentication())
            {
                return RedirectToPage("/Login");
            }

            if (!IsAdmin)
            {
                ErrorMessage = "Access denied. Administrator role required.";
                await LoadDataAsync();
                return Page();
            }

            CreateRequest = createRequest;

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .Select(x => new { Field = x.Key, Errors = x.Value!.Errors.Select(e => e.ErrorMessage).ToList() })
                    .ToList();

                _logger.LogWarning("ModelState is invalid. Errors: {Errors}",
                    string.Join("; ", errors.Select(e => $"{e.Field}: {string.Join(", ", e.Errors)}")));

                ErrorMessage = "Please correct the validation errors.";
                TempData["ShowCreateModal"] = true;
                await LoadDataAsync();
                return Page();
            }

            try
            {
                var result = await _apiService!.PostAsync<CreateLocationRequest, LocationDto>("location", createRequest);
                if (result != null)
                {
                    SuccessMessage = "Location created successfully!";
                    CreateRequest = null;
                }
                else
                {
                    ErrorMessage = "Failed to create location.";
                    TempData["ShowCreateModal"] = true;
                }
            }
            catch
            {
                ErrorMessage = "An error occurred while creating the location.";
                TempData["ShowCreateModal"] = true;
            }

            await LoadDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostUpdateAsync([FromForm] UpdateLocationRequest updateRequest)
        {
            if (!CheckAuthentication())
            {
                return RedirectToPage("/Login");
            }

            CreateRequest = null;

            if (!IsAdmin)
            {
                ErrorMessage = "Access denied. Administrator role required.";
                await LoadDataAsync();
                return Page();
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .Select(x => new { Field = x.Key, Errors = x.Value!.Errors.Select(e => e.ErrorMessage).ToList() })
                    .ToList();

                _logger.LogWarning("ModelState is invalid. Errors: {Errors}",
                    string.Join("; ", errors.Select(e => $"{e.Field}: {string.Join(", ", e.Errors)}")));

                ErrorMessage = "Please correct the validation errors.";
                TempData["ShowUpdateModal"] = updateRequest.LocationId.ToString();
                UpdateRequest = updateRequest;
                await LoadDataAsync();
                return Page();
            }

            try
            {
                var result = await _apiService!.PutAsync<UpdateLocationRequest, LocationDto>("location", updateRequest);
                if (result != null)
                {
                    SuccessMessage = "Location updated successfully!";
                    UpdateRequest = null;
                }
                else
                {
                    ErrorMessage = "Failed to update location.";
                    TempData["ShowUpdateModal"] = updateRequest.LocationId.ToString();
                    UpdateRequest = updateRequest;
                }
            }
            catch
            {
                ErrorMessage = "An error occurred while updating the location.";
                TempData["ShowUpdateModal"] = updateRequest.LocationId.ToString();
                UpdateRequest = updateRequest;
            }

            await LoadDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int locationId)
        {
            if (!CheckAuthentication())
            {
                return RedirectToPage("/Login");
            }

            CreateRequest = null;

            if (!IsAdmin)
            {
                ErrorMessage = "Access denied. Administrator role required.";
                await LoadDataAsync();
                return Page();
            }

            try
            {
                var result = await _apiService!.DeleteAsync($"location/{locationId}");
                if (result)
                {
                    SuccessMessage = "Location deleted successfully!";
                }
                else
                {
                    ErrorMessage = "Failed to delete location.";
                }
            }
            catch
            {
                ErrorMessage = "An error occurred while deleting the location.";
            }

            await LoadDataAsync();
            return Page();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                Locations = await _apiService!.GetAsync<List<LocationDto>>("location") ?? new List<LocationDto>();
            }
            catch
            {
                Locations = new List<LocationDto>();
            }
        }
    }
}
