using TasklyApp.Models;

namespace TasklyApp.Views
{
    public partial class CompletedPage : ContentPage
    {
        public CompletedPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            Dispatcher.Dispatch(() =>
            {
                CompletedListView.ItemsSource = null;
                CompletedListView.ItemsSource = AppData.CompletedItems;
            });
        }

        async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is not ToDoClass selected) return;
            CompletedListView.SelectedItem = null;
            await Navigation.PushAsync(new EditCompletedPage(selected));
        }

        async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is int id)
            {
                bool confirm = await DisplayAlert("Delete Task", "Are you sure you want to delete this task?", "Delete", "Cancel");
                if (!confirm) return;

                var item = AppData.CompletedItems.FirstOrDefault(t => t.item_id == id);
                if (item != null) AppData.CompletedItems.Remove(item);
            }
        }
    }
}