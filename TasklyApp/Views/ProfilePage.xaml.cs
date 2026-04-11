using TasklyApp.Services;

namespace TasklyApp.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(100);

        var sessionService = Handler?.MauiContext?.Services.GetService<SessionService>();
        if (sessionService?.CurrentUser != null)
        {
            NameLabel.Text = $"Name: {sessionService.CurrentUser.fname} {sessionService.CurrentUser.lname}";
            EmailLabel.Text = $"Email: {sessionService.CurrentUser.email}";
        }
    }

    private async void OnSignOutClicked(object? sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Logout", "Do you want to logout?", "Yes", "No");
        if (!confirm) return;

        var sessionService = Handler?.MauiContext?.Services.GetService<SessionService>();
        sessionService?.Clear();
        Application.Current!.MainPage = new NavigationPage(new SignInPage());
    }
}