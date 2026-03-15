using System.Collections.ObjectModel;
using TasklyApp.Models;

namespace TasklyApp
{
    public static class AppData
    {
        public static ObservableCollection<ToDoClass> TodoItems { get; } = new ObservableCollection<ToDoClass>
        {
            new ToDoClass { item_id = 1, item_name = "Buy groceries", item_description = "Milk, eggs, bread", status = "todo", user_id = 1 },
            new ToDoClass { item_id = 2, item_name = "Morning run", item_description = "30 minutes around the park", status = "todo", user_id = 1 },
        };

        public static ObservableCollection<ToDoClass> CompletedItems { get; } = new ObservableCollection<ToDoClass>
        {
            new ToDoClass { item_id = 3, item_name = "Submit report", item_description = "Q3 quarterly report", status = "completed", user_id = 1 },
        };

        public static string CurrentUserName { get; set; } = "User";
        public static string CurrentUserEmail { get; set; } = "user@example.com";

        private static int _nextId = 10;
        public static int NextId() => _nextId++;
    }
}