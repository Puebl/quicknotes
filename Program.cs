using System.Text.Json;

var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
var dir = Path.Combine(appData, "QuickNotes");
Directory.CreateDirectory(dir);
var dbPath = Path.Combine(dir, "notes.json");

var notes = new List<string>();
if (File.Exists(dbPath))
{
    try { notes = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(dbPath)) ?? new(); }
    catch { notes = new(); }
}

if (args.Length == 0) { Console.WriteLine("Usage: add <text> | list | find <query>"); return; }

switch (args[0].ToLower())
{
    case "add":
        var text = string.Join(" ", args.Skip(1));
        if (string.IsNullOrWhiteSpace(text)) { Console.WriteLine("Nothing to add."); return; }
        notes.Add(text);
        File.WriteAllText(dbPath, JsonSerializer.Serialize(notes, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine("Added.");
        break;
    case "list":
        if (notes.Count == 0) Console.WriteLine("No notes.");
        else for (int i = 0; i < notes.Count; i++) Console.WriteLine($"{i+1}. {notes[i]}");
        break;
    case "find":
        var q = string.Join(" ", args.Skip(1));
        var res = notes.Where(n => n.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        if (res.Count == 0) Console.WriteLine("No matches.");
        else foreach (var n in res) Console.WriteLine(n);
        break;
    default:
        Console.WriteLine("Unknown command.");
        break;
}
