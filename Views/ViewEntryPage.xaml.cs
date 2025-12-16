using LibreaXamarinFinal.Data;
using EntryModel = LibreaXamarinFinal.Models.Entry;

namespace LibreaXamarinFinal.Views;

public partial class ViewEntryPage : ContentPage
{
    private EntryDatabase _db;

    private EntryModel _entry;

    public ViewEntryPage(EntryDatabase db, EntryModel entry)
    {
        InitializeComponent();

        _db = db;
        _entry = entry;

        LblID.Text = $"ID: {entry.EntryID}";
        LblFirstName.Text = $"First Name: {entry.FirstName}";
        LblLastName.Text = $"Last Name: {entry.LastName}";
        LblBirthDate.Text = $"Birthdate: {entry.DateOfBirth:MMMM dd, yyyy}";
    }

    async void Delete_Clicked(object sender, EventArgs e)
    {
        await _db.DeleteEntryAsync(_entry);

        await Navigation.PopAsync();
    }
}