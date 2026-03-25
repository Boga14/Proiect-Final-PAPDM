using System.Collections.ObjectModel;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Storage;
using Proiect_Final.Models;
using Proiect_Final.Pages;

namespace Proiect_Final;

public partial class MainPage : ContentPage
{
    private readonly ObservableCollection<JournalEntry> entries = new();

    public MainPage()
    {
        InitializeComponent();

        EntryListSection.ItemsSource = entries;
        EntryListSection.EntrySelected += OnEntrySelected;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadEntriesAsync();
        await ShowLastActionNotificationAsync();
        await HeroImage.FadeTo(1, 600);

        StartAccelerometer();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        if (Accelerometer.Default.IsMonitoring)
        {
            Accelerometer.Default.ReadingChanged -= OnAccelerometerReadingChanged;
            Accelerometer.Default.Stop();
        }
    }

    private async Task LoadEntriesAsync()
    {
        entries.Clear();

        var list = await App.Database.GetEntriesAsync();
        foreach (var item in list)
            entries.Add(item);

        StatsSection.UpdateStats(entries.ToList());
    }

    private async Task ShowLastActionNotificationAsync()
    {
        var message = Preferences.Get("last_action_message", "");

        if (string.IsNullOrWhiteSpace(message))
            return;

        NotificationLabel.Text = message;
        NotificationFrame.Opacity = 0;
        NotificationFrame.IsVisible = true;

        await NotificationFrame.FadeTo(1, 300);
        await Task.Delay(1800);
        await NotificationFrame.FadeTo(0, 600);

        NotificationFrame.IsVisible = false;
        Preferences.Remove("last_action_message");
    }

    private void StartAccelerometer()
    {
        try
        {
            if (Accelerometer.Default.IsSupported)
            {
                if (!Accelerometer.Default.IsMonitoring)
                {
                    Accelerometer.Default.ReadingChanged += OnAccelerometerReadingChanged;
                    Accelerometer.Default.Start(SensorSpeed.UI);
                }

                SensorLabel.Text = "Accelerometru: activ";
            }
            else
            {
                SensorLabel.Text = "Accelerometru: nu este suportat pe acest dispozitiv.";
            }
        }
        catch
        {
            SensorLabel.Text = "Accelerometru: nu a putut fi pornit.";
        }
    }

    private void OnAccelerometerReadingChanged(object? sender, AccelerometerChangedEventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            var x = Math.Abs(e.Reading.Acceleration.X);
            var y = Math.Abs(e.Reading.Acceleration.Y);
            var z = Math.Abs(e.Reading.Acceleration.Z);

            if (x > 1.5 || y > 1.5 || z > 1.8)
                SensorLabel.Text = "Accelerometru: mișcare detectată";
            else
                SensorLabel.Text = "Accelerometru: dispozitiv stabil";
        });
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Shell.Current.Navigation.PushAsync(new AddEntryPage());
    }

    private async void OnEntrySelected(JournalEntry entry)
    {
        await Shell.Current.Navigation.PushAsync(new DetailPage(entry));
    }

    private async void OnAboutClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Despre aplicație",
            "Jurnal Personal este o aplicație pentru scrierea și salvarea înregistrărilor zilnice.",
            "OK");
    }
}