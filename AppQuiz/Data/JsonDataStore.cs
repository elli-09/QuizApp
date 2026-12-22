
using System;
using System.IO;
using System.Text.Json;

public class JsonDataStore
{
    private readonly string filePath;

    public JsonDataStore()
    {
        string directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Quizora");

        Directory.CreateDirectory(directory);

        filePath = Path.Combine(directory, "data.json");
    }

    public AppData Load()
    {
        if (!File.Exists(filePath))
        {
            return new AppData();
        }

        string json = File.ReadAllText(filePath);

        AppData data = JsonSerializer.Deserialize<AppData>(json);

        if (data == null)
        {
            return new AppData();
        }

        return data;
    }

    public void Save(AppData data)
    {
        string json = JsonSerializer.Serialize(
            data,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(filePath, json);
    }
}
