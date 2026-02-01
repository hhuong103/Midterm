using Midterm.Models;
using System.Text.Json;

public sealed class EquipmentStorage
{
    private readonly string _path =
        Path.Combine(FileSystem.AppDataDirectory, "equipments.json");

    public async Task<List<EquipmentItem>> LoadAsync()
    {
        if (!File.Exists(_path)) return new List<EquipmentItem>();

        var json = await File.ReadAllTextAsync(_path);
        return JsonSerializer.Deserialize<List<EquipmentItem>>(json) ?? new();
    }

    public async Task SaveAsync(IEnumerable<EquipmentItem> items)
    {
        var json = JsonSerializer.Serialize(items, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        await File.WriteAllTextAsync(_path, json);
    }
}
