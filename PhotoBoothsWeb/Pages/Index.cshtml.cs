using PhotoBoothsWeb.Services;

namespace PhotoBoothsWeb.Pages;

public class IndexModel : BaseAuthenticatedPage
{
    public IndexModel(ApiService apiService, AuthenticationService authService) : base(apiService, authService)
    {
    }
}
