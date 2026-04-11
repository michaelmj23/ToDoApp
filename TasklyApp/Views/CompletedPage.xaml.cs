using TasklyApp.Models;

namespace TasklyApp.Views
{
    public partial class CompletedPage : ContentPage
    {
        public CompletedPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            var items = await AppData.Api.GetItemsAsync("inactive", AppData.CurrentUserId);
            AppData.CompletedItems.Clear();
            foreach (var item in items) AppData.CompletedItems.Add(item);
            await Task.Delay(100);
            CompletedListView.ItemsSource = null;
            CompletedListView.ItemsSource = AppData.CompletedItems;
        }

        async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is not ToDoClass selected) return;
            CompletedListView.SelectedItem = null;
            await Navigation.PushAsync(new EditCompletedPage(selected));
        }

        async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is not Button btn || btn.CommandParameter is not int id) return;
            bool confirm = await DisplayAlert("Delete Task", "Are you sure you want to delete this task?", "Delete", "Cancel");
            if (!confirm) return;

            var (success, message) = await AppData.Api.DeleteItemAsync(id);
            if (success)
            {
                var item = AppData.CompletedItems.FirstOrDefault(t => t.item_id == id);
                if (item != null) AppData.CompletedItems.Remove(item);
            }
            else
            {
                await DisplayAlert("Error", message, "OK");
            }
        }
    }
}
