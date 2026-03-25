using SQLite;

namespace Proiect_Final.Models;

public class JournalEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Tags { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Mood { get; set; } = "Fericit";

    public DateTime EntryDate { get; set; } = DateTime.Now;

    public string ImagePath { get; set; } = "dotnet_bot.png";
}