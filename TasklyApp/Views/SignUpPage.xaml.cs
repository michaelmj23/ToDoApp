namespace TasklyApp.Views
{
    public partial class SignUpPage : ContentPage
    {
        public SignUpPage()
        {
            InitializeComponent();
        }

        async void OnSignUpClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameEntry.Text) ||
                string.IsNullOrWhiteSpace(EmailEntry.Text) ||
                string.IsNullOrWhiteSpace(PasswordEntry.Text) ||
                string.IsNullOrWhiteSpace(ConfirmPasswordEntry.Text))
            {
                await DisplayAlert("Error", "Please fill in all fields.", "OK");
                return;
            }

            if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
            {
                await DisplayAlert("Error", "Passwords do not match.", "OK");
                return;
            }

            AppData.CurrentUserName = UsernameEntry.Text.Trim();
            AppData.CurrentUserEmail = EmailEntry.Text.Trim();

            if (Application.Current?.Windows[0] is Window window)
                window.Page = new AppShell();
        }

        async void OnSignInClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}