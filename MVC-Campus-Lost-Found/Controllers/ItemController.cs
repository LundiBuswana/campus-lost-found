using Microsoft.AspNetCore.Authorization;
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

        // ===== PUBLIC: anyone can use these two =====

        // GET: Items
        // Anyone can see the list. The view does not show ClaimentName.
        public async Task<IActionResult> Index()
        {
            var items = await _context.Items
                .OrderByDescending(i => i.DateFound)
                .ThenByDescending(i => i.ItemID)
                .ToListAsync();

            return View(items);
        }

        // GET: Items/Create
        public IActionResult Create()
        {
            return View(new Item { DateFound = DateTime.Today });
        }

        // POST: Items/Create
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

            if (ModelState.IsValid)
            {
                item.Claimed = false;
                item.ClaimentName = null;

                _context.Add(item);
                await _context.SaveChangesAsync();   // this runs the INSERT

                TempData["Message"] = "Thank you! The item was added. Please hand it in at the lost-property desk.";
                return RedirectToAction(nameof(Create));
            }

            return View(item);
        }

        // ===== ADMIN ONLY: [Authorize] sends visitors to the login page =====

        // GET: Items/Manage
        // The admin sees every item, including who claimed it
        [Authorize]
        public async Task<IActionResult> Manage()
        {
            var items = await _context.Items
                .OrderByDescending(i => i.DateFound)
                .ThenByDescending(i => i.ItemID)
                .ToListAsync();

            return View(items);
        }

        // GET: Items/Claim/3
        // This shows the item and a box for the claimant's name
        [Authorize]
        public async Task<IActionResult> Claim(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.Items.FirstOrDefaultAsync(i => i.ItemID == id);
            if (item == null) return NotFound();

            return View(item);
        }

        // POST: Items/Claim
        // This runs when the admin clicks "Mark as claimed". It is my UPDATE.
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Claim(int id, string? claimentName)
        {
            var item = await _context.Items.FirstOrDefaultAsync(i => i.ItemID == id);
            if (item == null) return NotFound();

            // The claimant name is required
            if (string.IsNullOrWhiteSpace(claimentName))
            {
                ViewBag.Error = "Please type the claimant's name before marking the item as claimed.";
                return View(item);
            }

            item.Claimed = true;
            item.ClaimentName = claimentName.Trim();
            await _context.SaveChangesAsync();   // this runs the UPDATE

            TempData["Message"] = "Item marked as claimed by " + item.ClaimentName + ".";
            return RedirectToAction(nameof(Manage));
        }

        // GET: Items/Delete/3
        // This asks "are you sure?" and shows the item
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.Items.FirstOrDefaultAsync(i => i.ItemID == id);
            if (item == null) return NotFound();

            return View(item);
        }

        // POST: Items/Delete/3
        // The method name is DeleteConfirmed, but ActionName makes the address still say Delete
        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item != null)
            {
                _context.Items.Remove(item);
                await _context.SaveChangesAsync();   // this runs the DELETE
            }

            TempData["Message"] = "Item deleted.";
            return RedirectToAction(nameof(Manage));
        }
    }
}