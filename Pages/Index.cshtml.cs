using EventEase.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EventEase.Pages;

public class IndexModel : PageModel
{
    private readonly EventService _svc;
    public IEnumerable<EventEase.Models.Event> Events { get; set; } = Enumerable.Empty<EventEase.Models.Event>();

    public IndexModel(EventService svc)
    {
        _svc = svc;
    }

    public void OnGet()
    {
        Events = _svc.GetAll();
    }
}
