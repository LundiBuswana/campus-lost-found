using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Campus_Lost_Found.Data;
using MVC_Campus_Lost_Found.Models;

namespace MVC_Campus_Lost_Found.Controllers
{
    public class ItemsController : Controller
    {
        // This is my link to the database. ASP.NET gives it to me when the controller is created.
        private readonly ApplicationDbContext _context;

        public ItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Items
        // Anyone can see the list. Newest items come first.
        // The view shows the items but not ClaimentName, so visitors do not see who claimed.
        public async Task<IActionResult> Index()
        {
            var items = await _context.Items
                .OrderByDescending(i => i.DateFound)
                .ThenByDescending(i => i.ItemID)
                .ToListAsync();

            return View(items);
        }

        // GET: Items/Create
        // This shows the empty form. I start the date on today.
        public IActionResult Create()
        {
            return View(new Item { DateFound = DateTime.Today });
        }

        // POST: Items/Create
        // This runs when someone clicks the Add button. It is my version of btnAdd_Click.
        // Bind lists the only fields I accept from the form, so nobody can sneak in Claimed.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ItemName,Description,Category,LocationFound,DateFound")] Item item)
        {
            // The date cannot be in the future
            if (item.DateFound.Date > DateTime.Today)
            {
                ModelState.AddModelError("DateFound", "The date cannot be in the future.");
            }

            // ModelState is valid only when all my validation rules passed
            if (ModelState.IsValid)
            {
                // A new item always starts as not claimed
                item.Claimed = false;
                item.ClaimentName = null;

                _context.Add(item);
                await _context.SaveChangesAsync();   // this runs the INSERT

                // I show a thank-you message after I send the person back to a fresh form
                TempData["Message"] = "Thank you! The item was added. Please hand it in at the lost-property desk.";
                return RedirectToAction(nameof(Create));
            }

            // If something was wrong, I show the form again with the messages
            return View(item);
        }
    }
}