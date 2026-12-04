using System.ComponentModel.DataAnnotations;
using BulelaPortfolio.Models;
using BulelaPortfolio.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BulelaPortfolio.Pages;

public class IndexModel : PageModel
{
    private readonly ProfileService _profiles;
    private readonly MessageStore _messages;

    public IndexModel(ProfileService profiles, MessageStore messages)
    {
        _profiles = profiles;
        _messages = messages;
    }

    public Profile Profile { get; private set; } = new();

    [BindProperty]
    public ContactInput Input { get; set; } = new();

    [TempData]
    public string? Sent { get; set; }

    public void OnGet()
    {
        Profile = _profiles.Get();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Profile = _profiles.Get();

        // Bots fill in the hidden "website" field; people never see it.
        if (!string.IsNullOrEmpty(Input.Website))
        {
            Sent = "Thanks, your message was sent.";
            return RedirectToPage("/Index", null, null, "contact");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _messages.AddAsync(new ContactMessage
        {
            Name = Input.Name.Trim(),
            Email = Input.Email.Trim(),
            Message = Input.Message.Trim(),
            SentAtUtc = DateTime.UtcNow
        });

        Sent = $"Thanks {Input.Name.Trim()}, your message was sent. I'll reply to {Input.Email.Trim()}.";
        return RedirectToPage("/Index", null, null, "contact");
    }

    public class ContactInput
    {
        [Required(ErrorMessage = "Enter your name.")]
        [StringLength(80, ErrorMessage = "Keep your name under 80 characters.")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Enter your email address so I can reply.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address, like name@company.co.za.")]
        [StringLength(120)]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Write a message.")]
        [StringLength(3000, MinimumLength = 10, ErrorMessage = "Write a message between 10 and 3,000 characters.")]
        public string Message { get; set; } = "";

        public string? Website { get; set; }
    }
}
