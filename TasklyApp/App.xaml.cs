using TasklyApp.Views;
using ToDoMauiApp.Views;

namespace TasklyApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new NavigationPage(new SignInPage());
    }
}