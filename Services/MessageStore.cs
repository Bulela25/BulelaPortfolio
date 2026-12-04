using System.Text.Json;
using BulelaPortfolio.Models;

namespace BulelaPortfolio.Services;

// Saves contact-form messages to App_Data/messages.json (no database needed).
public class MessageStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private readonly string _path;

    public MessageStore(IWebHostEnvironment env, IConfiguration config)
    {
        // On Azure App Service the site folder can be read-only, so save to the
        // persistent %HOME%\data folder instead. Override with Inbox:DataFolder.
        var folder = config["Inbox:DataFolder"];
        if (string.IsNullOrWhiteSpace(folder))
        {
            var azureHome = Environment.GetEnvironmentVariable("HOME");
            folder = Environment.GetEnvironmentVariable("WEBSITE_SITE_NAME") is not null && !string.IsNullOrEmpty(azureHome)
                ? Path.Combine(azureHome, "data", "portfolio")
                : Path.Combine(env.ContentRootPath, "App_Data");
        }
        Directory.CreateDirectory(folder);
        _path = Path.Combine(folder, "messages.json");
    }

    public async Task AddAsync(ContactMessage message)
    {
        await Gate.WaitAsync();
        try
        {
            var all = await ReadAsync();
            all.Add(message);
            await File.WriteAllTextAsync(_path, JsonSerializer.Serialize(all, JsonOptions));
        }
        finally
        {
            Gate.Release();
        }
    }

    public async Task<List<ContactMessage>> GetAllAsync()
    {
        await Gate.WaitAsync();
        try
        {
            var all = await ReadAsync();
            return all.OrderByDescending(m => m.SentAtUtc).ToList();
        }
        finally
        {
            Gate.Release();
        }
    }

    private async Task<List<ContactMessage>> ReadAsync()
    {
        if (!File.Exists(_path)) return new List<ContactMessage>();
        var json = await File.ReadAllTextAsync(_path);
        if (string.IsNullOrWhiteSpace(json)) return new List<ContactMessage>();
        return JsonSerializer.Deserialize<List<ContactMessage>>(json) ?? new List<ContactMessage>();
    }
}
