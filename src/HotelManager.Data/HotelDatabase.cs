using System.Globalization;
using System.Security.Cryptography;
using Microsoft.Data.Sqlite;

namespace HotelManager.Data;

/// <summary>Stores the accounts and the stays in one SQLite file.</summary>
public sealed class HotelDatabase
{
    /// <summary>The rooms of the hotel are numbered from 1 to this number.</summary>
    public const int RoomCount = 12;

    private const int HashIterations = 600_000;
    private readonly string connectionString;

    public HotelDatabase(string path)
    {
        // Without pooling the file is closed after each call, so it can be copied or deleted at any time.
        connectionString = new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString();
        using var connection = Open();
        using var command = Command(connection, """
            CREATE TABLE IF NOT EXISTS users (
                name TEXT PRIMARY KEY COLLATE NOCASE,
                salt BLOB NOT NULL,
                hash BLOB NOT NULL,
                last_sign_in TEXT
            );
            CREATE TABLE IF NOT EXISTS stays (
                id INTEGER PRIMARY KEY,
                first_name TEXT NOT NULL,
                last_name TEXT NOT NULL,
                gender TEXT NOT NULL,
                id_number TEXT NOT NULL,
                room INTEGER NOT NULL,
                price TEXT NOT NULL,
                check_in TEXT NOT NULL,
                check_out TEXT NOT NULL
            );
            """);
        command.ExecuteNonQuery();
    }

    public bool HasUsers()
    {
        using var connection = Open();
        using var command = Command(connection, "SELECT EXISTS (SELECT 1 FROM users)");
        return (long)command.ExecuteScalar()! == 1;
    }

    public void AddUser(string name, string password)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new HotelException("Enter a user name.");
        if (password.Length < 8) throw new HotelException("The password needs at least 8 characters.");

        var salt = RandomNumberGenerator.GetBytes(16);
        using var connection = Open();
        using var command = Command(connection,
            "INSERT OR IGNORE INTO users (name, salt, hash) VALUES ($name, $salt, $hash)",
            ("$name", name.Trim()), ("$salt", salt), ("$hash", Hash(password, salt)));
        if (command.ExecuteNonQuery() == 0) throw new HotelException("This user name is taken.");
    }

    /// <summary>Returns whether the password belongs to this user, and stores the time when it does.</summary>
    public bool SignIn(string name, string password)
    {
        using var connection = Open();
        using (var select = Command(connection, "SELECT salt, hash FROM users WHERE name = $name", ("$name", name.Trim())))
        using (var reader = select.ExecuteReader())
        {
            if (!reader.Read()) return false;
            var hash = Hash(password, reader.GetFieldValue<byte[]>(0));
            if (!CryptographicOperations.FixedTimeEquals(hash, reader.GetFieldValue<byte[]>(1))) return false;
        }
        using var update = Command(connection, "UPDATE users SET last_sign_in = $now WHERE name = $name",
            ("$now", DateTime.UtcNow), ("$name", name.Trim()));
        update.ExecuteNonQuery();
        return true;
    }

    /// <summary>The rooms that are taken on at least one night between the two days.</summary>
    public IReadOnlySet<int> TakenRooms(DateOnly checkIn, DateOnly checkOut)
    {
        using var connection = Open();
        return TakenRooms(connection, null, checkIn, checkOut, exceptStay: 0);
    }

    /// <summary>Books all of the rooms for the guest, or none of them when one is taken.</summary>
    public void Book(Guest guest, IReadOnlyCollection<int> rooms, decimal price, DateOnly checkIn, DateOnly checkOut)
    {
        if (rooms.Count == 0) throw new HotelException("Choose a room.");

        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        foreach (var room in rooms)
        {
            var stay = new Stay(0, guest, room, price, checkIn, checkOut);
            Check(connection, transaction, stay);
            Write(connection, transaction, stay, """
                INSERT INTO stays (first_name, last_name, gender, id_number, room, price, check_in, check_out)
                VALUES ($firstName, $lastName, $gender, $idNumber, $room, $price, $checkIn, $checkOut)
                """);
        }
        transaction.Commit();
    }

    public void Update(Stay stay)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        Check(connection, transaction, stay);
        Write(connection, transaction, stay, """
            UPDATE stays SET first_name = $firstName, last_name = $lastName, gender = $gender, id_number = $idNumber,
                room = $room, price = $price, check_in = $checkIn, check_out = $checkOut
            WHERE id = $id
            """);
        transaction.Commit();
    }

    public void Delete(long stayId)
    {
        using var connection = Open();
        using var command = Command(connection, "DELETE FROM stays WHERE id = $id", ("$id", stayId));
        command.ExecuteNonQuery();
    }

    /// <summary>The stays whose guest has the text in the name, the newest first. Case and accents don't matter.</summary>
    public IReadOnlyList<Stay> Stays(string name = "")
    {
        using var connection = Open();
        using var command = Command(connection, """
            SELECT id, first_name, last_name, gender, id_number, room, price, check_in, check_out
            FROM stays ORDER BY check_in DESC, id DESC
            """);
        using var reader = command.ExecuteReader();
        var stays = new List<Stay>();
        while (reader.Read())
        {
            var guest = new Guest(reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetString(4));
            // SQLite only ignores the case of English letters, so the name is compared here.
            if (!Contains(guest.FullName, name.Trim())) continue;
            stays.Add(new Stay(reader.GetInt64(0), guest, reader.GetInt32(5), reader.GetDecimal(6),
                reader.GetFieldValue<DateOnly>(7), reader.GetFieldValue<DateOnly>(8)));
        }
        return stays;
    }

    private static bool Contains(string text, string part) =>
        CultureInfo.InvariantCulture.CompareInfo.IndexOf(
            text, part, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

    private static void Check(SqliteConnection connection, SqliteTransaction transaction, Stay stay)
    {
        if (string.IsNullOrWhiteSpace(stay.Guest.FirstName) || string.IsNullOrWhiteSpace(stay.Guest.LastName))
            throw new HotelException("Enter the first and last name of the guest.");
        if (stay.Room is < 1 or > RoomCount) throw new HotelException($"There is no room {stay.Room}.");
        if (stay.Price < 0) throw new HotelException("The price can't be negative.");
        if (stay.CheckOut <= stay.CheckIn) throw new HotelException("The check-out must be after the check-in.");
        if (TakenRooms(connection, transaction, stay.CheckIn, stay.CheckOut, stay.Id).Contains(stay.Room))
            throw new HotelException($"Room {stay.Room} is taken on these days.");
    }

    private static HashSet<int> TakenRooms(
        SqliteConnection connection, SqliteTransaction? transaction, DateOnly checkIn, DateOnly checkOut, long exceptStay)
    {
        using var command = Command(connection,
            "SELECT DISTINCT room FROM stays WHERE check_in < $checkOut AND check_out > $checkIn AND id <> $id",
            ("$checkIn", checkIn), ("$checkOut", checkOut), ("$id", exceptStay));
        command.Transaction = transaction;
        using var reader = command.ExecuteReader();
        var rooms = new HashSet<int>();
        while (reader.Read()) rooms.Add(reader.GetInt32(0));
        return rooms;
    }

    private static void Write(SqliteConnection connection, SqliteTransaction transaction, Stay stay, string sql)
    {
        using var command = Command(connection, sql,
            ("$id", stay.Id), ("$firstName", stay.Guest.FirstName.Trim()), ("$lastName", stay.Guest.LastName.Trim()),
            ("$gender", stay.Guest.Gender), ("$idNumber", stay.Guest.IdNumber.Trim()), ("$room", stay.Room),
            ("$price", stay.Price), ("$checkIn", stay.CheckIn), ("$checkOut", stay.CheckOut));
        command.Transaction = transaction;
        command.ExecuteNonQuery();
    }

    private static byte[] Hash(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, HashIterations, HashAlgorithmName.SHA256, 32);

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    private static SqliteCommand Command(
        SqliteConnection connection, string sql, params (string Name, object Value)[] parameters)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var (name, value) in parameters) command.Parameters.AddWithValue(name, value);
        return command;
    }
}
