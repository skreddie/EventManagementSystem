using DAL.Models;
using DAL.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace EventApp.Controllers
{
    public class EventController : Controller
    {
        private readonly IRepository _repository;

        public EventController(IRepository repository)
        {
            _repository = repository;
        }
        public IActionResult Index()
        {
            var eventss = _repository.ViewAllEvents();
            return View(eventss);
        }

        public IActionResult Details(int id) {
            var eventss = _repository.ViewEventById(id);
            return View(eventss);
        }

        [HttpGet]
        public IActionResult CreateEvent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateEvent(Event events){
            if (ModelState.IsValid)
            {
                _repository.CreateEvent(events);
                return RedirectToAction("Index");
                return View(events);
            }
            ViewBag.Message = "Error While Creating New Event";
            return View();
        }

        [HttpGet]
        public IActionResult EditEvent(int id) {
            var eventss = _repository.ViewEventById(id);
            return View(eventss);
        }

        [HttpPost]
        public IActionResult EditEvent(Event events) {
           
            if (ModelState.IsValid)
            {
                _repository.UpdateEvent(events);
                return RedirectToAction("Index",events);
            }
            ViewBag.Message = "Error While Editing View";
            return View();
        }

    }
}
