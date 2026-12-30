using System.Data.SQLite;
using System.IO;

namespace PhoenixImage.Services;

public class HistoryItem
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Prompt { get; set; } = "";
    public string NegativePrompt { get; set; } = "";
    public string Engine { get; set; } = "";
    public int Width { get; set; }
    public int Height { get; set; }
    public int Steps { get; set; }
    public double Guidance { get; set; }
    public long Seed { get; set; }
    public string ImagePath { get; set; } = "";
    public bool FileExists => !string.IsNullOrEmpty(ImagePath) && File.Exists(ImagePath);
}

public class HistoryService
{
    private readonly string _dbPath;

    public HistoryService()
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "PhoenixImage");
        Directory.CreateDirectory(dir);
        _dbPath = Path.Combine(dir, "history.db");
        Initialize();
    }

    private void Initialize()
    {
        using var conn = new SQLiteConnection($"Data Source={_dbPath};Version=3;");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS history (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                created_at TEXT NOT NULL,
                prompt TEXT NOT NULL,
                negative_prompt TEXT,
                engine TEXT NOT NULL,
                width INTEGER,
                height INTEGER,
                steps INTEGER,
                guidance REAL,
                seed INTEGER,
                image_path TEXT
            );";
        cmd.ExecuteNonQuery();
    }

    public void Add(HistoryItem item)
    {
        using var conn = new SQLiteConnection($"Data Source={_dbPath};Version=3;");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO history (created_at, prompt, negative_prompt, engine, width, height, steps, guidance, seed, image_path)
            VALUES (@created_at, @prompt, @negative_prompt, @engine, @width, @height, @steps, @guidance, @seed, @image_path);";
        cmd.Parameters.AddWithValue("@created_at", item.CreatedAt.ToString("o"));
        cmd.Parameters.AddWithValue("@prompt", item.Prompt);
        cmd.Parameters.AddWithValue("@negative_prompt", item.NegativePrompt ?? "");
        cmd.Parameters.AddWithValue("@engine", item.Engine);
        cmd.Parameters.AddWithValue("@width", item.Width);
        cmd.Parameters.AddWithValue("@height", item.Height);
        cmd.Parameters.AddWithValue("@steps", item.Steps);
        cmd.Parameters.AddWithValue("@guidance", item.Guidance);
        cmd.Parameters.AddWithValue("@seed", item.Seed);
        cmd.Parameters.AddWithValue("@image_path", item.ImagePath ?? "");
        cmd.ExecuteNonQuery();
    }

    public List<HistoryItem> GetAll(int limit = 200)
    {
        var list = new List<HistoryItem>();
        using var conn = new SQLiteConnection($"Data Source={_dbPath};Version=3;");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM history ORDER BY id DESC LIMIT @limit;";
        cmd.Parameters.AddWithValue("@limit", limit);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new HistoryItem
            {
                Id = reader.GetInt64(0),
                CreatedAt = DateTime.Parse(reader.GetString(1)),
                Prompt = reader.GetString(2),
                NegativePrompt = reader.IsDBNull(3) ? "" : reader.GetString(3),
                Engine = reader.GetString(4),
                Width = reader.GetInt32(5),
                Height = reader.GetInt32(6),
                Steps = reader.GetInt32(7),
                Guidance = reader.GetDouble(8),
                Seed = reader.GetInt64(9),
                ImagePath = reader.IsDBNull(10) ? "" : reader.GetString(10)
            });
        }
        return list;
    }

    public void Delete(long id)
    {
        using var conn = new SQLiteConnection($"Data Source={_dbPath};Version=3;");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM history WHERE id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}
