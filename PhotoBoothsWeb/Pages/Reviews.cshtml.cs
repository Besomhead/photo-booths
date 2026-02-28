using Microsoft.AspNetCore.Mvc;
using PhotoBoothsWeb.Models;
using PhotoBoothsWeb.Services;

namespace PhotoBoothsWeb.Pages
{
    public class ReviewsModel : BaseAuthenticatedPage
    {
        private readonly ILogger<ReviewsModel> _logger;

        public List<BoothReviewDto> Reviews { get; set; } = new();
        public List<PhotoBoothDto> PhotoBooths { get; set; } = new();
        public CreateBoothReviewRequest? CreateRequest { get; set; }
        public UpdateBoothReviewRequest? UpdateRequest { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;

        public ReviewsModel(ApiService apiService, AuthenticationService authService, ILogger<ReviewsModel> logger) : base(apiService, authService)
        {
            _logger = logger;
        }

        protected override async Task OnGetAuthenticatedAsync()
        {
            ModelState.Clear();
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnPostCreateAsync([FromForm] CreateBoothReviewRequest createRequest)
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
                var result = await _apiService!.PostAsync<CreateBoothReviewRequest, BoothReviewDto>("review", createRequest);
                if (result != null)
                {
                    SuccessMessage = "Review created successfully!";
                    CreateRequest = null;
                }
                else
                {
                    ErrorMessage = "Failed to create review.";
                    TempData["ShowCreateModal"] = true;
                }
            }
            catch
            {
                ErrorMessage = "An error occurred while creating the review.";
                TempData["ShowCreateModal"] = true;
            }

            await LoadDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostUpdateAsync([FromForm] UpdateBoothReviewRequest updateRequest)
        {
            if (!CheckAuthentication())
            {
                return RedirectToPage("/Login");
            }

            await LoadDataAsync();

            var review = Reviews.FirstOrDefault(r => r.ReviewId == updateRequest.ReviewId);
            if (CurrentUser?.UserId != review?.User?.UserId)
            {
                ErrorMessage = "Access denied.";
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
                TempData["ShowUpdateModal"] = updateRequest.ReviewId.ToString();
                UpdateRequest = updateRequest;
                await LoadDataAsync();
                return Page();
            }

            try
            {
                var result = await _apiService!.PutAsync<UpdateBoothReviewRequest, BoothReviewDto>("review", updateRequest);
                if (result != null)
                {
                    SuccessMessage = "Review updated successfully!";
                    UpdateRequest = null;
                }
                else
                {
                    ErrorMessage = "Failed to update review.";
                    TempData["ShowUpdateModal"] = updateRequest.ReviewId.ToString();
                    UpdateRequest = updateRequest;
                }
            }
            catch
            {
                ErrorMessage = "An error occurred while updating the review.";
                TempData["ShowUpdateModal"] = updateRequest.ReviewId.ToString();
                UpdateRequest = updateRequest;
            }

            await LoadDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int reviewId)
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
                var result = await _apiService!.DeleteAsync($"review/{reviewId}");
                if (result)
                {
                    SuccessMessage = "Review deleted successfully!";
                }
                else
                {
                    ErrorMessage = "Failed to delete review.";
                }
            }
            catch
            {
                ErrorMessage = "An error occurred while deleting the review.";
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

                var allReviews = new List<BoothReviewDto>();
                foreach (var booth in PhotoBooths)
                {
                    var reviews = await _apiService.GetAsync<List<BoothReviewDto>>($"review/booth/{booth.BoothId}");
                    if (reviews != null)
                    {
                        foreach (var review in reviews)
                        {
                            review.Booth = booth;
                        }
                        allReviews.AddRange(reviews);
                    }
                }
                Reviews = allReviews.OrderByDescending(r => r.ReviewDate).ToList();
            }
            catch
            {
                PhotoBooths = new List<PhotoBoothDto>();
                Reviews = new List<BoothReviewDto>();
            }
        }
    }
}
