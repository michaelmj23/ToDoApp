using TasklyApp.Services;
using ToDoMauiApp.Services;
using ToDoMauiApp.Views;

namespace TasklyApp.Views;

public partial class SignInPage : ContentPage
{
    private readonly ApiService _apiService;
    private readonly SessionService _sessionService;

    public SignInPage()
    {
        InitializeComponent();

        _apiService = Application.Current?.Handler?.MauiContext?.Services.GetService<ApiService>()
                     ?? new ApiService();

        _sessionService = Application.Current?.Handler?.MauiContext?.Services.GetService<SessionService>()
                          ?? new SessionService();
    }

    private async void OnSignInClicked(object? sender, EventArgs e)
    {
        string email = EmailEntry.Text?.Trim() ?? string.Empty;
        string password = PasswordEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Missing Input", "Please enter email and password.", "OK");
            return;
        }

        SignInButton.IsEnabled = false;
        SignInButton.Text = "Signing in...";

        var result = await _apiService.SignInAsync(email, password);

        SignInButton.IsEnabled = true;
        SignInButton.Text = "Sign In";

        if (!result.Success || result.User == null)
        {
            await DisplayAlert("Sign In Failed", result.Message, "OK");
            return;
        }

        _sessionService.SetUser(result.User);

        await DisplayAlert(
            "Success",
            $"Welcome, {result.User.fname} {result.User.lname}",
            "OK");

        Application.Current!.MainPage = new MainTabPage();
    }

    private async void OnGoToSignUpClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new SignUpPage());
    }
}