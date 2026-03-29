using TasklyApp.Models;

namespace TasklyApp.Services;

public class SessionService
{
    public UserSession? CurrentUser { get; private set; }

    public void SetUser(UserSession user)
    {
        CurrentUser = user;
    }

    public void Clear()
    {
        CurrentUser = null;
    }
}