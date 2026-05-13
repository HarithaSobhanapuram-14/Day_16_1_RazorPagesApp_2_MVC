using Assignment2_MVCApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assignment2_MVCApp.Controllers
{
    public class PersonController : Controller
    {
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Person person)
        {
            return View("Result", person);
        }
    }
}