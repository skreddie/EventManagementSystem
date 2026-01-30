using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public interface IRepository
    {
        IEnumerable<Event> ViewAllEvents();

        Event ViewEventById(int id);

        bool CreateEvent(Event events);

        bool UpdateEvent(Event events);
    }
}
