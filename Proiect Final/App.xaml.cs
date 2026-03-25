using System.IO;
using Proiect_Final.Services;

namespace Proiect_Final;

public partial class App : Application
{
    public static JournalDatabase Database { get; private set; } = null!;

    public App()
    {
        InitializeComponent();

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "journal_entries.db3");
        Database = new JournalDatabase(dbPath);
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}