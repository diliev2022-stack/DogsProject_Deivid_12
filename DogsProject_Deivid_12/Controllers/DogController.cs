using DogsProject_Deivid_12.Data;
using DogsProject_Deivid_12.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace DogsProject_Deivid_12.Controllers
{
    public class DogController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DogController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var dogs = _context.Dogs.ToList();
            return View(dogs);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Dog dog)
        {
            if (!ModelState.IsValid)
            {
                return View(dog);
            }

            _context.Dogs.Add(dog);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
