using EventEase.Models;
using EventEase.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class RegisterModel : PageModel
{
    private readonly EventService _svc;
    [BindProperty]
    public Registration Registration { get; set; } = new();

    public Event? Event { get; set; }

    public RegisterModel(EventService svc)
    {
        _svc = svc;
    }

    public IActionResult OnGet(int? eventId)
    {
        if (eventId == null)
        {
            // If no event selected, redirect back to the index where user can choose an event
            return RedirectToPage("/Index");
        }

        Event = _svc.GetById(eventId.Value);
        if (Event == null) return NotFound();

        Registration.EventId = Event.Id;
        return Page();
    }

    public IActionResult OnPost()
    {
        Event = _svc.GetById(Registration.EventId);
        if (Event == null) return NotFound();

        if (!ModelState.IsValid) return Page();

        var ok = _svc.Register(Registration);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, "Registration failed (maybe already registered).");
            return Page();
        }

        // save user info to session
        HttpContext.Session.SetString("userName", Registration.Name);
        HttpContext.Session.SetString("userEmail", Registration.Email);

        TempData["Message"] = "Registration successful.";
        return RedirectToPage("/Index");
    }
}
