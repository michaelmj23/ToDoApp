namespace TasklyApp.Views
{
    public partial class SignInPage : ContentPage
    {
        public SignInPage()
        {
            InitializeComponent();
        }

        async void OnSignInClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EmailEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                await DisplayAlert("Error", "Please fill in all fields.", "OK");
                return;
            }

            AppData.CurrentUserEmail = EmailEntry.Text.Trim();
            AppData.CurrentUserName = EmailEntry.Text.Split('@')[0];

            if (Application.Current?.Windows[0] is Window window)
                window.Page = new AppShell();
        }

        async void OnSignUpClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SignUpPage());
        }
    }
}