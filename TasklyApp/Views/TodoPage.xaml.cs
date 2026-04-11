using TasklyApp.Models;

namespace TasklyApp.Views
{
    public partial class TodoPage : ContentPage
    {
        public TodoPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            var items = await AppData.Api.GetItemsAsync("active", AppData.CurrentUserId);
            AppData.TodoItems.Clear();
            foreach (var item in items) AppData.TodoItems.Add(item);
            await Task.Delay(100);
            TodoListView.ItemsSource = null;
            TodoListView.ItemsSource = AppData.TodoItems;
        }

        async void OnAddClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddTodoPage());
        }

        async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is not ToDoClass selected) return;
            TodoListView.SelectedItem = null;
            await Navigation.PushAsync(new EditTodoPage(selected));
        }

        async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is not Button btn || btn.CommandParameter is not int id) return;
            bool confirm = await DisplayAlert("Delete Task", "Are you sure you want to delete this task?", "Delete", "Cancel");
            if (!confirm) return;

            var (success, message) = await AppData.Api.DeleteItemAsync(id);
            if (success)
            {
                var item = AppData.TodoItems.FirstOrDefault(t => t.item_id == id);
                if (item != null) AppData.TodoItems.Remove(item);
            }
            else
            {
                await DisplayAlert("Error", message, "OK");
            }
        }

        async void OnCompleteClicked(object sender, EventArgs e)
        {
            if (sender is not Button btn || btn.CommandParameter is not int id) return;
            bool confirm = await DisplayAlert("Complete Task", "Mark this task as completed?", "Yes", "No");
            if (!confirm) return;

            var (success, message) = await AppData.Api.ChangeStatusAsync(id, "inactive");
            if (success)
            {
                var item = AppData.TodoItems.FirstOrDefault(t => t.item_id == id);
                if (item != null)
                {
                    AppData.TodoItems.Remove(item);
                    item.status = "inactive";
                    AppData.CompletedItems.Add(item);
                }
            }
            else
            {
                await DisplayAlert("Error", message, "OK");
            }
        }
    }
}
