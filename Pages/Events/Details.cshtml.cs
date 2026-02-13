using EventEase.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EventEase.Pages.Events;

public class DetailsModel : PageModel
{
    private readonly EventService _svc;
    public EventEase.Models.Event? Event { get; set; }

    public DetailsModel(EventService svc)
    {
        _svc = svc;
    }

    public IActionResult OnGet(int eventId)
    {
        Event = _svc.GetById(eventId);
        if (Event == null) return NotFound();
        return Page();
    }
}
