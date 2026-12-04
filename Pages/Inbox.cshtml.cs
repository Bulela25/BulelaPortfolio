using System.Security.Cryptography;
using System.Text;
using BulelaPortfolio.Models;
using BulelaPortfolio.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BulelaPortfolio.Pages;

// Private page at /Inbox that lists contact-form messages.
// Set the password with the Inbox__Password environment variable (or appsettings / user secrets).
public class InboxModel : PageModel
{
    private readonly MessageStore _messages;
    private readonly IConfiguration _config;

    public InboxModel(MessageStore messages, IConfiguration config)
    {
        _messages = messages;
        _config = config;
    }

    [BindProperty]
    public string? Password { get; set; }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_config["Inbox:Password"]);
    public bool Unlocked { get; private set; }
    public string? Error { get; private set; }
    public List<ContactMessage> Messages { get; private set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!IsConfigured)
        {
            return Page();
        }

        if (!PasswordMatches(Password, _config["Inbox:Password"]!))
        {
            Error = "That password is wrong. Try again.";
            return Page();
        }

        Unlocked = true;
        Messages = await _messages.GetAllAsync();
        return Page();
    }

    private static bool PasswordMatches(string? given, string expected)
    {
        var a = SHA256.HashData(Encoding.UTF8.GetBytes(given ?? ""));
        var b = SHA256.HashData(Encoding.UTF8.GetBytes(expected));
        return CryptographicOperations.FixedTimeEquals(a, b);
    }
}
