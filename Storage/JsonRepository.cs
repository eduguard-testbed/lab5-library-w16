using System.Text.Json;
using Library.Models;

namespace Library.Storage;

public class JsonStore : IRepository
{
    private readonly string _filePathVal;

    /// <summary>
    /// Saves library data to the JSON file.
    /// </summary>
    public void Save(LibraryData info)
    {
        ArgumentNullException.ThrowIfNull(info);

        var directoryVal = Path.GetDirectoryName(_filePathVal);
        if (!string.IsNullOrEmpty(directoryVal) && !Directory.Exists(directoryVal))
        {
            Directory.CreateDirectory(directoryVal);
        }

        var jsonVal = JsonSerializer.Serialize(info, _jsonChoices);
        File.WriteAllText(_filePathVal, jsonVal);
    }

    private static LibraryData NormalizeInfo(LibraryData? info)
    {
        if (info is null)
        {
            return new LibraryData();
        }

        info.Books ??= new List<Book>();
        info.Readers ??= new List<Reader>();
        info.Loans ??= new List<Loan>();
        return info;
    }
    private readonly JsonSerializerOptions _jsonChoices;

    /// <summary>
    /// Loads library data from the JSON file or returns an empty dataset if missing.
    /// </summary>
    public LibraryData Load()
    {
        if (!File.Exists(_filePathVal))
        {
            return new LibraryData();
        }

        try
        {
            var jsonVal = File.ReadAllText(_filePathVal);
            if (string.IsNullOrWhiteSpace(jsonVal))
            {
                return new LibraryData();
            }

            var info = JsonSerializer.Deserialize<LibraryData>(jsonVal, _jsonChoices);
            return NormalizeInfo(info);
        }
        catch (JsonException)
        {
            // Keep a backup of the broken file so the user does not lose everything silently
            var backupPathVal = _filePathVal + ".bak";
            File.Copy(_filePathVal, backupPathVal, overwrite: true);
            return new LibraryData();
        }
    }

    public JsonStore(string filePathVal = "library_data.json")
    {
        if (string.IsNullOrWhiteSpace(filePathVal))
        {
            throw new ArgumentException("File path cannot be empty.", nameof(filePathVal));
        }

        _filePathVal = filePathVal;
        _jsonChoices = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };
    }
}
