using TasklyApp.Services;
using ToDoMauiApp.Services;

namespace TasklyApp.Views;

public partial class SignUpPage : ContentPage
{
    private readonly ApiService _apiService;

    public SignUpPage()
    {
        InitializeComponent();
        _apiService = Application.Current?.Handler?.MauiContext?.Services.GetService<ApiService>()
                     ?? new ApiService();
    }

    private async void OnSignUpClicked(object? sender, EventArgs e)
    {
        string firstName = FirstNameEntry.Text?.Trim() ?? string.Empty;
        string lastName = LastNameEntry.Text?.Trim() ?? string.Empty;
        string email = EmailEntry.Text?.Trim() ?? string.Empty;
        string password = PasswordEntry.Text ?? string.Empty;
        string confirmPassword = ConfirmPasswordEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(confirmPassword))
        {
            await DisplayAlert("Missing Input", "Please complete all fields.", "OK");
            return;
        }

        if (password != confirmPassword)
        {
            await DisplayAlert("Password Error", "Passwords do not match.", "OK");
            return;
        }

        SignUpButton.IsEnabled = false;
        SignUpButton.Text = "Creating account...";

        var result = await _apiService.SignUpAsync(firstName, lastName, email, password, confirmPassword);

        SignUpButton.IsEnabled = true;
        SignUpButton.Text = "Sign Up";

        if (result.Success)
        {
            await DisplayAlert("Success", result.Message, "OK");
            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlert("Sign Up Failed", result.Message, "OK");
        }
    }

    private async void OnBackToSignInClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}