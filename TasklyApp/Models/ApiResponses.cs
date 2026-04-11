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

public class GetItemsResponse
{
    public int status { get; set; }
    public Dictionary<string, ToDoClass>? data { get; set; }
}

public class AddItemResponse
{
    public int status { get; set; }
    public ToDoClass? data { get; set; }
    public string message { get; set; } = string.Empty;
}

public class SimpleResponse
{
    public int status { get; set; }
    public string message { get; set; } = string.Empty;
}