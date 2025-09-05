using Graduation.Models;
using Microsoft.AspNetCore.Mvc;

namespace ITIGraduation.Controllers
{
    public class EventController : Controller
    {


        EventsContext context = new EventsContext();
        public IActionResult Index()
        {
            var username = HttpContext.Session.GetString("Username");

            if (username == "admin") 
            {
                var events = context.Events.ToList();
                return View("AdminIndex",events);
            }
            else
            {
                var events = context.Events.ToList();
                return View("UserIndex",events); 
            }
        }

        public IActionResult Details(int id)
        {
            var ev = context.Events.FirstOrDefault(e => e.EventId == id);
            return View(ev);
        }
       [HttpGet]
        public IActionResult Create() 
        { 
            return View();
        }
     

        [HttpPost]
        public IActionResult Create(Event model, DateTime date)
        {
           
            model.Date = DateOnly.FromDateTime(date);

            if (string.IsNullOrWhiteSpace(model.Title))
                ModelState.AddModelError("Title", "Title is required");

            if (string.IsNullOrWhiteSpace(model.OrganizerName))
                ModelState.AddModelError("OrganizerName", "Organizer name is required");

            if (ModelState.IsValid)
            {
                context.Events.Add(model);
                context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(model);
        }



        public IActionResult Delete(int id) 
        {
            var events = context.Events.FirstOrDefault(e=>e.EventId == id);
            if (events != null)
            {
                context.Events.Remove(events);
                context.SaveChanges();
            }
          
          return RedirectToAction("Index");
           
        
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var ev = context.Events.Find(id);
            if (ev == null) return NotFound();
            return View(ev); 
        }


        [HttpPost]
        public IActionResult Edit(int id, Event model)
        {
            if (string.IsNullOrWhiteSpace(model.OrganizerName))
            {
                ModelState.AddModelError("OrganizerName", "Organizer name is required");
            }

            if (ModelState.IsValid)
            {
                var existing = context.Events.Find(id);
                if (existing == null) return NotFound();

                
                existing.Title = model.Title;
                existing.Date = model.Date;
                existing.Description = model.Description;
                existing.OrganizerName = model.OrganizerName;

                context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(model);
        }

    }
}
