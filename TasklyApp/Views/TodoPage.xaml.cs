using TasklyApp.Models;

namespace TasklyApp.Views
{
    public partial class TodoPage : ContentPage
    {
        public TodoPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            Dispatcher.Dispatch(() =>
            {
                TodoListView.ItemsSource = null;
                TodoListView.ItemsSource = AppData.TodoItems;
            });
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
            if (sender is Button btn && btn.CommandParameter is int id)
            {
                bool confirm = await DisplayAlert("Delete Task", "Are you sure you want to delete this task?", "Delete", "Cancel");
                if (!confirm) return;

                var item = AppData.TodoItems.FirstOrDefault(t => t.item_id == id);
                if (item != null) AppData.TodoItems.Remove(item);
            }
        }

        async void OnCompleteClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is int id)
            {
                bool confirm = await DisplayAlert("Complete Task", "Mark this task as completed?", "Yes", "No");
                if (!confirm) return;

                var item = AppData.TodoItems.FirstOrDefault(t => t.item_id == id);
                if (item != null)
                {
                    AppData.TodoItems.Remove(item);
                    item.status = "completed";
                    AppData.CompletedItems.Add(item);
                }
            }
        }
    }
}