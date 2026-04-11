using System.Collections.ObjectModel;
using TasklyApp.Models;
using TasklyApp.Services;

namespace TasklyApp
{
    public static class AppData
    {
        public static ObservableCollection<ToDoClass> TodoItems { get; } = new();
        public static ObservableCollection<ToDoClass> CompletedItems { get; } = new();

        public static string CurrentUserName { get; set; } = "";
        public static string CurrentUserEmail { get; set; } = "";
        public static int CurrentUserId { get; set; }

        public static ApiService Api { get; } = new ApiService();
    }
}