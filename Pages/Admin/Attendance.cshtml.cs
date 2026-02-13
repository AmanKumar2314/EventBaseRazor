using EventEase.Models;
using EventEase.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EventEase.Pages.Admin;

public class AttendanceModel : PageModel
{
    private readonly EventService _svc;
    public IEnumerable<Event> Events { get; set; } = Enumerable.Empty<Event>();

    public AttendanceModel(EventService svc)
    {
        _svc = svc;
    }

    public void OnGet()
    {
        Events = _svc.GetAll();
    }

    public IEnumerable<Registration> GetRegistrations(int eventId) => _svc.GetRegistrations(eventId);

    public int GetRegistrationCount(int eventId) => GetRegistrations(eventId).Count();

    public IActionResult OnPost(int eventId, string email, bool attended)
    {
        _svc.MarkAttendance(eventId, email, attended);
        return RedirectToPage();
    }
}
