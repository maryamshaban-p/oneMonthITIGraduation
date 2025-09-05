using Graduation.Models;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace Graduation.Controllers
{
    public class AccountController : Controller
    {
        EventsContext context;

        public AccountController()
        {
            context = new EventsContext();

        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User u)
        {
            if (u.UserName != null && u.Password != null)
            {


                context.Users.Add(u);
                context.SaveChanges();
                return RedirectToAction("Login");

            }
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Login(string username, string password)
        {

            var user = context.Users.FirstOrDefault(u => u.UserName == username && u.Password == password);


            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("Username", user.UserName);

                return RedirectToAction("Index", "Event");
            }
            ViewBag.msg = "Invaild Username or Password";
            return View();
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
