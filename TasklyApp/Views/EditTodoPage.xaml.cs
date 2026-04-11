using TasklyApp.Models;

namespace TasklyApp.Views
{
    public partial class EditTodoPage : ContentPage
    {
        private readonly ToDoClass _item;

        public EditTodoPage(ToDoClass item)
        {
            InitializeComponent();
            _item = item;
            TitleEntry.Text = item.item_name;
            DetailsEntry.Text = item.item_description;
        }

        async void OnUpdateClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleEntry.Text))
            {
                await DisplayAlert("Error", "Title cannot be empty.", "OK");
                return;
            }

            var (success, message) = await AppData.Api.UpdateItemAsync(
                _item.item_id,
                TitleEntry.Text.Trim(),
                DetailsEntry.Text?.Trim() ?? "");

            if (success)
            {
                _item.item_name = TitleEntry.Text.Trim();
                _item.item_description = DetailsEntry.Text?.Trim() ?? "";
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Error", message, "OK");
            }
        }

        async void OnCompleteClicked(object sender, EventArgs e)
        {
            var (success, message) = await AppData.Api.ChangeStatusAsync(_item.item_id, "inactive");
            if (success)
            {
                AppData.TodoItems.Remove(_item);
                _item.status = "inactive";
                AppData.CompletedItems.Add(_item);
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Error", message, "OK");
            }
        }

        async void OnDeleteClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Delete", "Are you sure you want to delete this task?", "Delete", "Cancel");
            if (!confirm) return;

            var (success, message) = await AppData.Api.DeleteItemAsync(_item.item_id);
            if (success)
            {
                AppData.TodoItems.Remove(_item);
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Error", message, "OK");
            }
        }
    }
}
