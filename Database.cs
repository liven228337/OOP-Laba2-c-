using Microsoft.Data.Sqlite;

namespace SubscriptionsWinFormsLab2.Data;

public static class Database
{
    private const string DatabaseFileName = "subscriptions.db";
    public static string ConnectionString => $"Data Source={DatabaseFileName}";

    public static void Initialize()
    {
        using SqliteConnection connection = new(ConnectionString);
        connection.Open();

        string sql = """
        CREATE TABLE IF NOT EXISTS Subscriptions (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ServiceName TEXT NOT NULL,
            BasePrice REAL NOT NULL,
            SubscriptionType TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS VideoSubscriptions (
            SubscriptionId INTEGER PRIMARY KEY,
            VideoQuality TEXT NOT NULL,
            ScreensCount INTEGER NOT NULL,
            FOREIGN KEY (SubscriptionId) REFERENCES Subscriptions(Id) ON DELETE CASCADE
        );

        CREATE TABLE IF NOT EXISTS MusicSubscriptions (
            SubscriptionId INTEGER PRIMARY KEY,
            OfflineMode INTEGER NOT NULL,
            FamilyAccess INTEGER NOT NULL,
            FOREIGN KEY (SubscriptionId) REFERENCES Subscriptions(Id) ON DELETE CASCADE
        );
        """;
        using SqliteCommand command = new(sql, connection);
        command.ExecuteNonQuery();
    }
}
