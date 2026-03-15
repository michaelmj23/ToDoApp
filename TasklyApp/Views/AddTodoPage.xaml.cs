using TasklyApp.Models;

namespace TasklyApp.Views
{
    public partial class AddTodoPage : ContentPage
    {
        public AddTodoPage()
        {
            InitializeComponent();
        }

        async void OnAddClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleEntry.Text))
            {
                await DisplayAlert("Error", "Please enter a title.", "OK");
                return;
            }

            bool confirm = await DisplayAlert("Add Task", $"Add \"{TitleEntry.Text.Trim()}\" to your tasks?", "Add", "Cancel");
            if (!confirm) return;

            var newItem = new ToDoClass
            {
                item_id = AppData.NextId(),
                item_name = TitleEntry.Text.Trim(),
                item_description = DetailsEntry.Text?.Trim() ?? "",
                status = "todo",
                user_id = 1
            };

            AppData.TodoItems.Add(newItem);
            await Navigation.PopAsync();
        }
    }
}