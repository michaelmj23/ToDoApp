namespace TasklyApp.Views;

public class MainTabPage : TabbedPage
{
    public MainTabPage()
    {
        Children.Add(new NavigationPage(new TodoPage()) { Title = "To Do" });
        Children.Add(new NavigationPage(new CompletedPage()) { Title = "Completed" });
        Children.Add(new NavigationPage(new ProfilePage()) { Title = "Profile" });
    }
}