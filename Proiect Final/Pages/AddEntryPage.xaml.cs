using Microsoft.Maui.Storage;
using Proiect_Final.Models;

namespace Proiect_Final.Pages;

public partial class AddEntryPage : ContentPage
{
    private JournalEntry? editingEntry;

    public AddEntryPage()
    {
        InitializeComponent();

        MoodPicker.ItemsSource = new List<string>
        {
            "Fericit",
            "Calm",
            "Obosit",
            "Trist",
            "Motivat"
        };

        MoodPicker.SelectedIndex = 0;
        EntryDatePicker.Date = DateTime.Today;
    }

    public AddEntryPage(JournalEntry entry) : this()
    {
        editingEntry = entry;

        Title = "Editează înregistrarea";
        TitleEntry.Text = entry.Title;
        TagsEntry.Text = entry.Tags;
        ContentEditor.Text = entry.Content;
        EntryDatePicker.Date = entry.EntryDate;

        var moodList = MoodPicker.ItemsSource.Cast<string>().ToList();
        var moodIndex = moodList.IndexOf(entry.Mood);

        if (moodIndex >= 0)
            MoodPicker.SelectedIndex = moodIndex;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlert("Eroare", "Titlul este obligatoriu.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(ContentEditor.Text))
        {
            await DisplayAlert("Eroare", "Conținutul este obligatoriu.", "OK");
            return;
        }

        var entry = editingEntry ?? new JournalEntry();

        entry.Title = TitleEntry.Text.Trim();
        entry.Tags = TagsEntry.Text?.Trim() ?? "";
        entry.Content = ContentEditor.Text.Trim();
        entry.Mood = MoodPicker.SelectedItem?.ToString() ?? "Fericit";
        entry.EntryDate = EntryDatePicker.Date ?? DateTime.Today;
        entry.ImagePath = "dotnet_bot.png";

        await App.Database.SaveEntryAsync(entry);

        Preferences.Set("last_action_message", "Înregistrarea a fost salvată cu succes.");

        await DisplayAlert("Succes", "Înregistrarea a fost salvată.", "OK");
        await Shell.Current.Navigation.PopAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.Navigation.PopAsync();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        HeaderImage.Opacity = 0;
        await HeaderImage.FadeTo(1, 700);
    }
}