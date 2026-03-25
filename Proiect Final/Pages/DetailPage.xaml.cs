using Microsoft.Maui.Storage;
using Proiect_Final.Models;

namespace Proiect_Final.Pages;

public partial class DetailPage : ContentPage
{
    private JournalEntry currentEntry;

    public DetailPage(JournalEntry entry)
    {
        InitializeComponent();
        currentEntry = entry;
        LoadData();
    }

    private void LoadData()
    {
        TitleLabel.Text = currentEntry.Title;
        DateLabel.Text = $"Data: {currentEntry.EntryDate:dd/MM/yyyy}";
        MoodLabel.Text = $"Stare: {currentEntry.Mood}";
        TagsLabel.Text = $"Etichete: {currentEntry.Tags}";
        ContentLabel.Text = currentEntry.Content;
        EntryImage.Source = currentEntry.ImagePath;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var refreshed = await App.Database.GetEntryAsync(currentEntry.Id);
        if (refreshed != null)
        {
            currentEntry = refreshed;
            LoadData();
        }

        EntryImage.Scale = 0.8;
        await EntryImage.ScaleTo(1, 400);
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        await Shell.Current.Navigation.PushAsync(new AddEntryPage(currentEntry));
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        await DeleteCurrentEntryAsync();
    }

    private async void OnDeleteToolbarClicked(object sender, EventArgs e)
    {
        await DeleteCurrentEntryAsync();
    }

    private async Task DeleteCurrentEntryAsync()
    {
        bool answer = await DisplayAlert(
            "Confirmare",
            "Sigur dorești să ștergi această înregistrare?",
            "Da",
            "Nu");

        if (!answer)
            return;

        await App.Database.DeleteEntryAsync(currentEntry);
        Preferences.Set("last_action_message", "Înregistrarea a fost ștearsă.");
        await DisplayAlert("Șters", "Înregistrarea a fost ștearsă.", "OK");
        await Shell.Current.Navigation.PopAsync();
    }
}