using EventEase.Models;
using EventEase.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EventEase.Pages.Events;

public class EditModel : PageModel
{
    private readonly EventService _svc;
    [BindProperty]
    public Event? Event { get; set; }

    public EditModel(EventService svc)
    {
        _svc = svc;
    }

    public IActionResult OnGet(int eventId)
    {
        Event = _svc.GetById(eventId);
        if (Event == null) return NotFound();
        return Page();
    }

    public IActionResult OnPost()
    {
        if (Event == null) return NotFound();
        if (!ModelState.IsValid) return Page();

        var ok = _svc.UpdateEvent(Event);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, "Unable to update event.");
            return Page();
        }

        TempData["Message"] = "Event updated.";
        return RedirectToPage("/Index");
    }
}
