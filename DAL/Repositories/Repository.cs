using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class Repository : IRepository
    {
        private readonly EventDbContext _context;

        public Repository(EventDbContext context)
        {
            _context = context;
        }

        public bool CreateEvent(Event events)
        {
            try
            {
                _context.Events.Add(events);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool UpdateEvent(Event events)
        {
            try
            {
                var existing = _context.Events.Find(events);
                if (existing == null) { return false; }

                existing.Name = events.Name;
                existing.Budget = events.Budget;
                existing.Location = events.Location;
                existing.Type = events.Type;
                existing.Date = events.Date;
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public IEnumerable<Event> ViewAllEvents()
        {
            try
            {
                return _context.Events.ToList();
            }
            catch (Exception)
            {
                return Enumerable.Empty<Event>();
            }
        }

        public Event ViewEventById(int id)
        {
            return _context.Events.Find(id);
        }
    }
}
