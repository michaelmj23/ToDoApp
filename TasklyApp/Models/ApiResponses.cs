namespace TasklyApp.Models;

public class SignUpResponse
{
    public int status { get; set; }
    public string message { get; set; } = string.Empty;
}

public class SignInResponse
{
    public int status { get; set; }
    public UserSession? data { get; set; }
    public string message { get; set; } = string.Empty;
}