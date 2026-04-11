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
        NameLabel.Text = AppData.CurrentUserName;
        EmailLabel.Text = AppData.CurrentUserEmail;
    }

    private async void OnSignOutClicked(object? sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Logout", "Do you want to logout?", "Yes", "No");
        if (!confirm) return;

        Application.Current!.MainPage = new NavigationPage(new SignInPage());
    }
}