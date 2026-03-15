using TasklyApp.Models;

namespace TasklyApp.Views
{
    public partial class EditCompletedPage : ContentPage
    {
        private ToDoClass _item;

        public EditCompletedPage(ToDoClass item)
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
            _item.item_name = TitleEntry.Text.Trim();
            _item.item_description = DetailsEntry.Text?.Trim() ?? "";
            await Navigation.PopAsync();
        }

        async void OnIncompleteClicked(object sender, EventArgs e)
        {
            AppData.CompletedItems.Remove(_item);
            _item.status = "todo";
            AppData.TodoItems.Add(_item);
            await Navigation.PopAsync();
        }

        async void OnDeleteClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Delete", "Are you sure you want to delete this task?", "Delete", "Cancel");
            if (confirm)
            {
                AppData.CompletedItems.Remove(_item);
                await Navigation.PopAsync();
            }
        }
    }
}