using Microsoft.Data.Sqlite;
using SubscriptionsWinFormsLab2.Models;

namespace SubscriptionsWinFormsLab2.Data;

public class SubscriptionRepository
{
    public List<Subscription> GetAll()
    {
        List<Subscription> result = new();
        using SqliteConnection connection = new(Database.ConnectionString);
        connection.Open();

        string sql = """
        SELECT s.Id, s.ServiceName, s.BasePrice, s.SubscriptionType,
               v.VideoQuality, v.ScreensCount,
               m.OfflineMode, m.FamilyAccess
        FROM Subscriptions s
        LEFT JOIN VideoSubscriptions v ON s.Id = v.SubscriptionId
        LEFT JOIN MusicSubscriptions m ON s.Id = m.SubscriptionId
        ORDER BY s.Id;
        """;

        using SqliteCommand command = new(sql, connection);
        using SqliteDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            string serviceName = reader.GetString(1);
            decimal basePrice = Convert.ToDecimal(reader.GetDouble(2));
            string type = reader.GetString(3);

            if (type == "Video")
                result.Add(new VideoSubscription(id, serviceName, basePrice, reader.GetString(4), reader.GetInt32(5)));
            else if (type == "Music")
                result.Add(new MusicSubscription(id, serviceName, basePrice, reader.GetInt32(6) == 1, reader.GetInt32(7) == 1));
        }
        return result;
    }

    public int Create(Subscription subscription)
    {
        using SqliteConnection connection = new(Database.ConnectionString);
        connection.Open();
        using SqliteTransaction transaction = connection.BeginTransaction();

        try
        {
            string type = subscription is VideoSubscription ? "Video" : "Music";

            using SqliteCommand insertMain = connection.CreateCommand();
            insertMain.Transaction = transaction;
            insertMain.CommandText = """
            INSERT INTO Subscriptions (ServiceName, BasePrice, SubscriptionType)
            VALUES ($name, $price, $type);
            SELECT last_insert_rowid();
            """;
            insertMain.Parameters.AddWithValue("$name", subscription.ServiceName);
            insertMain.Parameters.AddWithValue("$price", subscription.BasePrice);
            insertMain.Parameters.AddWithValue("$type", type);
            int newId = Convert.ToInt32((long)insertMain.ExecuteScalar()!);

            if (subscription is VideoSubscription video)
            {
                using SqliteCommand insertVideo = connection.CreateCommand();
                insertVideo.Transaction = transaction;
                insertVideo.CommandText = """
                INSERT INTO VideoSubscriptions (SubscriptionId, VideoQuality, ScreensCount)
                VALUES ($id, $quality, $screens);
                """;
                insertVideo.Parameters.AddWithValue("$id", newId);
                insertVideo.Parameters.AddWithValue("$quality", video.VideoQuality);
                insertVideo.Parameters.AddWithValue("$screens", video.ScreensCount);
                insertVideo.ExecuteNonQuery();
            }
            else if (subscription is MusicSubscription music)
            {
                using SqliteCommand insertMusic = connection.CreateCommand();
                insertMusic.Transaction = transaction;
                insertMusic.CommandText = """
                INSERT INTO MusicSubscriptions (SubscriptionId, OfflineMode, FamilyAccess)
                VALUES ($id, $offline, $family);
                """;
                insertMusic.Parameters.AddWithValue("$id", newId);
                insertMusic.Parameters.AddWithValue("$offline", music.OfflineMode ? 1 : 0);
                insertMusic.Parameters.AddWithValue("$family", music.FamilyAccess ? 1 : 0);
                insertMusic.ExecuteNonQuery();
            }

            transaction.Commit();
            return newId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void Update(Subscription subscription)
    {
        using SqliteConnection connection = new(Database.ConnectionString);
        connection.Open();
        using SqliteTransaction transaction = connection.BeginTransaction();

        try
        {
            using SqliteCommand updateMain = connection.CreateCommand();
            updateMain.Transaction = transaction;
            updateMain.CommandText = """
            UPDATE Subscriptions SET ServiceName = $name, BasePrice = $price WHERE Id = $id;
            """;
            updateMain.Parameters.AddWithValue("$name", subscription.ServiceName);
            updateMain.Parameters.AddWithValue("$price", subscription.BasePrice);
            updateMain.Parameters.AddWithValue("$id", subscription.Id);
            updateMain.ExecuteNonQuery();

            if (subscription is VideoSubscription video)
            {
                using SqliteCommand updateVideo = connection.CreateCommand();
                updateVideo.Transaction = transaction;
                updateVideo.CommandText = """
                UPDATE VideoSubscriptions SET VideoQuality = $quality, ScreensCount = $screens WHERE SubscriptionId = $id;
                """;
                updateVideo.Parameters.AddWithValue("$quality", video.VideoQuality);
                updateVideo.Parameters.AddWithValue("$screens", video.ScreensCount);
                updateVideo.Parameters.AddWithValue("$id", video.Id);
                updateVideo.ExecuteNonQuery();
            }
            else if (subscription is MusicSubscription music)
            {
                using SqliteCommand updateMusic = connection.CreateCommand();
                updateMusic.Transaction = transaction;
                updateMusic.CommandText = """
                UPDATE MusicSubscriptions SET OfflineMode = $offline, FamilyAccess = $family WHERE SubscriptionId = $id;
                """;
                updateMusic.Parameters.AddWithValue("$offline", music.OfflineMode ? 1 : 0);
                updateMusic.Parameters.AddWithValue("$family", music.FamilyAccess ? 1 : 0);
                updateMusic.Parameters.AddWithValue("$id", music.Id);
                updateMusic.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void Delete(int id)
    {
        using SqliteConnection connection = new(Database.ConnectionString);
        connection.Open();

        string sql = """
        DELETE FROM VideoSubscriptions WHERE SubscriptionId = $id;
        DELETE FROM MusicSubscriptions WHERE SubscriptionId = $id;
        DELETE FROM Subscriptions WHERE Id = $id;
        """;
        using SqliteCommand command = new(sql, connection);
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}
