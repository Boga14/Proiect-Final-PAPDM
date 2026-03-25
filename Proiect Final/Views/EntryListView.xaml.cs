using System.Collections.Generic;
using System.Linq;
using Proiect_Final.Models;

namespace Proiect_Final.Views;

public partial class EntryListView : ContentView
{
    public EntryListView()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty ItemsSourceProperty =
        BindableProperty.Create(
            nameof(ItemsSource),
            typeof(IEnumerable<JournalEntry>),
            typeof(EntryListView),
            default(IEnumerable<JournalEntry>));

    public IEnumerable<JournalEntry>? ItemsSource
    {
        get => (IEnumerable<JournalEntry>?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public event Action<JournalEntry>? EntrySelected;

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is JournalEntry entry)
        {
            EntrySelected?.Invoke(entry);
            EntriesCollectionView.SelectedItem = null;
        }
    }
}