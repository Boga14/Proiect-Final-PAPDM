using System.Linq;
using Proiect_Final.Models;

namespace Proiect_Final.Views;

public partial class StatsView : ContentView
{
    public StatsView()
    {
        InitializeComponent();
    }

    public void UpdateStats(List<JournalEntry> entries)
    {
        CountLabel.Text = $"Total înregistrări: {entries.Count}";

        if (entries.Count == 0)
        {
            LatestDateLabel.Text = "Ultima dată: -";
            MoodLabel.Text = "Ultima stare: -";
            return;
        }

        var latest = entries.OrderByDescending(x => x.EntryDate).First();

        LatestDateLabel.Text = $"Ultima dată: {latest.EntryDate:dd/MM/yyyy}";
        MoodLabel.Text = $"Ultima stare: {latest.Mood}";
    }
}