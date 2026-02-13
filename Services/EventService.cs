using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        private readonly List<Event> _events = new();
        private readonly Dictionary<int, List<Registration>> _registrations = new();

        public EventService()
        {
            // seed sample events
            _events.Add(new Event { Id = 1, Title = "Intro to C#", Description = "Beginner-friendly C# workshop.", Date = DateTime.Today.AddDays(7), Location = "Room 101", Capacity = 50 });
            _events.Add(new Event { Id = 2, Title = "ASP.NET Core Deep Dive", Description = "Build web apps with Razor Pages.", Date = DateTime.Today.AddDays(14), Location = "Auditorium", Capacity = 100 });
        }

        public IEnumerable<Event> GetAll() => _events.OrderBy(e => e.Date);

        public Event? GetById(int id) => _events.FirstOrDefault(e => e.Id == id);

        public IEnumerable<Registration> GetRegistrations(int eventId) => _registrations.ContainsKey(eventId) ? _registrations[eventId] : Enumerable.Empty<Registration>();

        public bool Register(Registration reg)
        {
            var ev = GetById(reg.EventId);
            if (ev == null) return false;

            if (!_registrations.ContainsKey(ev.Id)) _registrations[ev.Id] = new List<Registration>();

            // simple duplicate check
            if (_registrations[ev.Id].Any(r => r.Email.Equals(reg.Email, StringComparison.OrdinalIgnoreCase))) return false;

            // capacity check
            if (ev.Capacity > 0 && _registrations[ev.Id].Count >= ev.Capacity) return false;

            _registrations[ev.Id].Add(reg);
            return true;
        }

        public void MarkAttendance(int eventId, string email, bool attended)
        {
            if (!_registrations.ContainsKey(eventId)) return;
            var reg = _registrations[eventId].FirstOrDefault(r => r.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            if (reg != null) reg.Attended = attended;
        }

        public bool UpdateEvent(Event updated)
        {
            var existing = GetById(updated.Id);
            if (existing == null) return false;
            existing.Title = updated.Title;
            existing.Description = updated.Description;
            existing.Date = updated.Date;
            existing.Location = updated.Location;
            existing.Capacity = updated.Capacity;
            return true;
        }
    }
}
