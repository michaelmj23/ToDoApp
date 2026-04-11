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

            var (success, message, item) = await AppData.Api.AddItemAsync(
                TitleEntry.Text.Trim(),
                DetailsEntry.Text?.Trim() ?? "",
                AppData.CurrentUserId);

            if (success && item != null)
            {
                AppData.TodoItems.Add(item);
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Error", message, "OK");
            }
        }
    }
}
