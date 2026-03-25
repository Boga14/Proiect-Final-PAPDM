using SQLite;
using Proiect_Final.Models;

namespace Proiect_Final.Services;

public class JournalDatabase
{
    private SQLiteAsyncConnection? _database;
    private bool _isInitialized;

    public JournalDatabase(string dbPath)
    {
        DatabasePath = dbPath;
    }

    public string DatabasePath { get; }

    private async Task InitAsync()
    {
        if (_isInitialized && _database != null)
            return;

        _database = new SQLiteAsyncConnection(DatabasePath);
        await _database.CreateTableAsync<JournalEntry>();
        _isInitialized = true;
    }

    public async Task<List<JournalEntry>> GetEntriesAsync()
    {
        await InitAsync();

        return await _database!
            .Table<JournalEntry>()
            .OrderByDescending(x => x.EntryDate)
            .ToListAsync();
    }

    public async Task<JournalEntry?> GetEntryAsync(int id)
    {
        await InitAsync();

        return await _database!
            .Table<JournalEntry>()
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveEntryAsync(JournalEntry entry)
    {
        await InitAsync();

        if (entry.Id != 0)
            return await _database!.UpdateAsync(entry);

        return await _database!.InsertAsync(entry);
    }

    public async Task<int> DeleteEntryAsync(JournalEntry entry)
    {
        await InitAsync();
        return await _database!.DeleteAsync(entry);
    }
}