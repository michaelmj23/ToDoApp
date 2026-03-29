namespace TasklyApp.Views;

public class MainTabPage : TabbedPage
{
    public MainTabPage()
    {
        Children.Add(new NavigationPage(new ContentPage
        {
            Title = "Home",
            Content = new VerticalStackLayout
            {
                Padding = 20,
                Children =
                {
                    new Label
                    {
                        Text = "Signed in successfully.",
                        FontSize = 24
                    }
                }
            }
        })
        { Title = "Home" });
    }
}