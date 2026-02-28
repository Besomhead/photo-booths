using Microsoft.AspNetCore.Mvc;
using PhotoBoothsWeb.Models;
using PhotoBoothsWeb.Services;

namespace PhotoBoothsWeb.Pages
{
    public class BookingsModel : BaseAuthenticatedPage
    {
        private readonly ILogger<BookingsModel> _logger;

        public List<BookingDto> Bookings { get; set; } = new();
        public List<PhotoBoothDto> PhotoBooths { get; set; } = new();
        public CreateBookingRequest? CreateRequest { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;

        public BookingsModel(ApiService apiService, AuthenticationService authService, ILogger<BookingsModel> logger) : base(apiService, authService)
        {
            _logger = logger;
        }

        protected override async Task OnGetAuthenticatedAsync()
        {
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnPostCreateAsync([FromForm] CreateBookingRequest createRequest)
        {
            if (!CheckAuthentication())
            {
                return RedirectToPage("/Login");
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
                createRequest.UserId = CurrentUser!.UserId;

                var result = await _apiService!.PostAsync<CreateBookingRequest, BookingDto>("booking", createRequest);
                if (result != null)
                {
                    SuccessMessage = "Booking created successfully!";
                    CreateRequest = null;
                    ModelState.Clear();
                }
                else
                {
                    ErrorMessage = "Failed to create booking.";
                    TempData["ShowCreateModal"] = true;
                }
            }
            catch
            {
                ErrorMessage = "An error occurred while creating the booking.";
                TempData["ShowCreateModal"] = true;
            }

            await LoadDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostUpdateStatusAsync([FromForm] UpdateBookingStatusRequest updateRequest)
        {
            if (!CheckAuthentication())
            {
                return RedirectToPage("/Login");
            }

            await LoadDataAsync();

            var booking = Bookings.FirstOrDefault(b => b.BookingId == updateRequest.BookingId);
            if (!IsAdmin && CurrentUser?.UserId != booking?.User?.UserId)
            {
                ErrorMessage = "Access denied.";
                return Page();
            }

            try
            {
                var result = await _apiService!.PutAsync<UpdateBookingStatusRequest, BookingDto>("booking", updateRequest);
                if (result != null)
                {
                    SuccessMessage = "Booking status updated successfully!";
                }
                else
                {
                    ErrorMessage = "Failed to update booking status.";
                }
            }
            catch
            {
                ErrorMessage = "An error occurred while updating the booking status.";
            }

            await LoadDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int bookingId)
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
                var result = await _apiService!.DeleteAsync($"booking/{bookingId}");
                if (result)
                {
                    SuccessMessage = "Booking deleted successfully!";
                }
                else
                {
                    ErrorMessage = "Failed to delete booking.";
                }
            }
            catch
            {
                ErrorMessage = "An error occurred while deleting the booking.";
            }

            await LoadDataAsync();
            return Page();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var boothsTask = _apiService!.GetAsync<List<PhotoBoothDto>>("booth");
                PhotoBooths = await boothsTask ?? new List<PhotoBoothDto>();

                if (IsAdmin)
                {
                    var allBookings = new List<BookingDto>();
                    foreach (var booth in PhotoBooths)
                    {
                        var bookings = await _apiService.GetAsync<List<BookingDto>>($"booking/booth/{booth.BoothId}");
                        if (bookings != null)
                        {
                            foreach (var booking in bookings)
                            {
                                booking.Booth = booth;
                            }
                            allBookings.AddRange(bookings);
                        }
                    }
                    Bookings = allBookings.DistinctBy(b => b.BookingId).OrderByDescending(b => b.StartDateTime).ToList();
                }
                else
                {
                    var bookings = await _apiService.GetAsync<List<BookingDto>>($"booking/user/{CurrentUser!.UserId}");
                    if (bookings != null)
                    {
                        foreach (var booking in bookings)
                        {
                            booking.User = CurrentUser;
                        }
                        Bookings = bookings;
                    }
                    else
                    {
                        Bookings = new List<BookingDto>();
                    }
                }
            }
            catch
            {
                PhotoBooths = new List<PhotoBoothDto>();
                Bookings = new List<BookingDto>();
            }
        }
    }
}
