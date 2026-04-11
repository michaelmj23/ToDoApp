using TasklyApp.Services;

namespace TasklyApp.Views;

public partial class ProfilePage : ContentPage
{
    private readonly SessionService _sessionService;

    public ProfilePage()
    {
        InitializeComponent();
        _sessionService = Application.Current?.Handler?.MauiContext?.Services.GetService<SessionService>()
                          ?? new SessionService();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Dispatcher.Dispatch(() =>
        {
            if (_sessionService.CurrentUser != null)
            {
                NameLabel.Text = $"Name: {_sessionService.CurrentUser.fname} {_sessionService.CurrentUser.lname}";
                EmailLabel.Text = $"Email: {_sessionService.CurrentUser.email}";
            }
            else
            {
                NameLabel.Text = "Name:";
                EmailLabel.Text = "Email:";
            }
        });
    }

    private async void OnSignOutClicked(object? sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Logout", "Do you want to logout?", "Yes", "No");
        if (!confirm) return;

        _sessionService.Clear();
        Application.Current!.MainPage = new NavigationPage(new SignInPage());
    }
}