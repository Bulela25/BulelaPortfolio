using System.Text.Json;
using BulelaPortfolio.Models;

namespace BulelaPortfolio.Services;

// Loads Data/profile.json. The file is re-read whenever it changes,
// so you can update your content without restarting the site.
public class ProfileService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    private readonly string _path;
    private readonly object _lock = new();
    private Profile? _cached;
    private DateTime _loadedWriteTime;

    public ProfileService(IWebHostEnvironment env)
    {
        _path = Path.Combine(env.ContentRootPath, "Data", "profile.json");
    }

    public Profile Get()
    {
        lock (_lock)
        {
            var writeTime = File.GetLastWriteTimeUtc(_path);
            if (_cached is null || writeTime != _loadedWriteTime)
            {
                var json = File.ReadAllText(_path);
                _cached = JsonSerializer.Deserialize<Profile>(json, JsonOptions)
                          ?? throw new InvalidOperationException("Data/profile.json is empty.");
                _loadedWriteTime = writeTime;
            }
            return _cached;
        }
    }
}
