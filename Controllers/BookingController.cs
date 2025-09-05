using Graduation.Models;
using Microsoft.AspNetCore.Mvc;

namespace Graduation.Controllers
{
    public class BookingController : Controller
    {
        EventsContext context = new EventsContext() ;
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Book(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            
            var alreadyBooked = context.Bookings.Any(b => b.UserId == userId && b.EventId == id);
            if (!alreadyBooked)
            {
                var booking = new Booking { UserId = userId.Value, EventId = id };
                context.Bookings.Add(booking);
                context.SaveChanges();
            }

            return RedirectToAction("MyBookings");
        }
        public IActionResult MyBookings()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var bookings = context.Bookings
                .Where(b => b.UserId == userId)
                .Select(b => new
                {
                    Event = context.Events.FirstOrDefault(e => e.EventId == b.EventId)
                })
                .ToList();

            return View(bookings);
        }
    }
}
