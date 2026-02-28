using Microsoft.AspNetCore.Mvc;
using PhotoBoothsWeb.Models;
using PhotoBoothsWeb.Services;

namespace PhotoBoothsWeb.Pages
{
    public class PhotoBoothsModel : BaseAuthenticatedPage
    {
        private readonly ILogger<PhotoBoothsModel> _logger;

        public List<PhotoBoothDto> PhotoBooths { get; set; } = new();
        public List<LocationDto> Locations { get; set; } = new();
        public CreatePhotoBoothRequest? CreateRequest { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;

        public PhotoBoothsModel(ApiService apiService, AuthenticationService authService, ILogger<PhotoBoothsModel> logger) : base(apiService, authService)
        {
            _logger = logger;
        }

        protected override async Task OnGetAuthenticatedAsync()
        {
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnPostCreateAsync([FromForm] CreatePhotoBoothRequest createRequest)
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
                var result = await _apiService!.PostAsync<CreatePhotoBoothRequest, PhotoBoothDto>("booth", createRequest);
                if (result != null)
                {
                    SuccessMessage = "Photo booth created successfully!";
                    CreateRequest = null;
                    ModelState.Clear();
                }
                else
                {
                    ErrorMessage = "Failed to create photo booth.";
                    TempData["ShowCreateModal"] = true;
                }
            }
            catch
            {
                ErrorMessage = "An error occurred while creating the photo booth.";
                TempData["ShowCreateModal"] = true;
            }

            await LoadDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostUpdateAvailabilityAsync([FromForm] UpdateBoothAvailabilityRequest updateRequest)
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

            try
            {
                var result = await _apiService!.PutAsync<UpdateBoothAvailabilityRequest, PhotoBoothDto>("booth/availability", updateRequest);
                if (result != null)
                {
                    SuccessMessage = "Availability updated successfully!";
                }
                else
                {
                    ErrorMessage = "Failed to update availability.";
                }
            }
            catch
            {
                ErrorMessage = "An error occurred while updating availability.";
            }

            await LoadDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int boothId)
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

            try
            {
                var result = await _apiService!.DeleteAsync($"booth/{boothId}");
                if (result)
                {
                    SuccessMessage = "Photo booth deleted successfully!";
                }
                else
                {
                    ErrorMessage = "Failed to delete photo booth.";
                }
            }
            catch
            {
                ErrorMessage = "An error occurred while deleting the photo booth.";
            }

            await LoadDataAsync();
            return Page();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var boothsTask = _apiService!.GetAsync<List<PhotoBoothDto>>("booth");
                var locationsTask = _apiService.GetAsync<List<LocationDto>>("location");

                await Task.WhenAll(boothsTask, locationsTask);

                PhotoBooths = await boothsTask ?? new List<PhotoBoothDto>();
                Locations = await locationsTask ?? new List<LocationDto>();
            }
            catch
            {
                PhotoBooths = new List<PhotoBoothDto>();
                Locations = new List<LocationDto>();
            }
        }
    }
}