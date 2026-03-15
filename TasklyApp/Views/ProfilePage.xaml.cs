namespace TasklyApp.Views
{
    public partial class ProfilePage : ContentPage
    {
        public ProfilePage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            NameLabel.Text = AppData.CurrentUserName;
            EmailLabel.Text = AppData.CurrentUserEmail;
        }

        void OnSignOutClicked(object sender, EventArgs e)
        {
            if (Application.Current?.Windows[0] is Window window)
                window.Page = new NavigationPage(new SignInPage());
        }
    }
}