using LibreaXamarinFinal.Data;

using EntryModel = LibreaXamarinFinal.Models.Entry;

namespace LibreaXamarinFinal.Views;

public partial class AddEntryPage : ContentPage
{
    private EntryDatabase _db;
    public AddEntryPage(EntryDatabase db)
    {
        InitializeComponent();
        _db = db;
    }
    async void Add_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FirstNameEntry.Text) ||
            string.IsNullOrWhiteSpace(LastNameEntry.Text))
        {
            await DisplayAlert("Error", "Please fill all fields.", "OK");
            return;
        }

        DateTime dob = (DateTime)DobPicker.Date;

        var model = new LibreaXamarinFinal.Models.Entry
        {
            FirstName = FirstNameEntry.Text,
            LastName = LastNameEntry.Text,
            DateOfBirth = dob
        };

        // Save to SQLite
        await _db.SaveEntryAsync(model);

        // Optional: show a toast if you have CommunityToolkit.Maui configured
        // await CommunityToolkit.Maui.Alerts.Toast.Make("Entry added.").Show();

        // Navigate back to MainPage which will reload list in OnAppearing
        await Navigation.PopAsync();
    }
}