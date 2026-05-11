using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ASPzaMastilo.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace ASPzaMastilo.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Client> _userManager;

        public BookingsController(ApplicationDbContext context, UserManager<Client> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Bookings
        public async Task<IActionResult> Index()
        {
            // Важно: .Include(b => b.Tattoo) казва на базата да зареди и информацията за татуировката
            var bookings = await _context.Bookings.Include(b => b.TattooModel).ToListAsync();
            return View(bookings);
        }

        //public async Task<IActionResult> Index()
        //{
        //    var applicationDbContext = _context.Bookings.Include(b => b.TattooModel);
        //    return View(await applicationDbContext.ToListAsync());
        //}

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.TattooModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            var tattooModels = _context.TattooModels
                .Select(t => new SelectListItem
                {
                    Value = t.ID.ToString(),
                    Text = t.Name
                })
                .ToList();

            ViewBag.TattooModelId = tattooModels; // This must match the asp-items in your view

            return View();
        }
        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,DateRegister,CreateOn,TattooModelId, Notes, BodyPart")] Booking booking)
        {
            ModelState.Remove("ClientId");
            ModelState.Remove("Client");

            // Set the ClientId to the currently logged-in user's ID
            booking.ClientId = _userManager.GetUserId(User);

            if (ModelState.IsValid)
            {
                _context.Add(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // This line ensures the dropdown is populated again if the form is invalid
            ViewData["TattooModelId"] = new SelectList(_context.TattooModels, "Id", "Name", booking.TattooModelId);
            return View(booking);
        }

        // КРИТИЧЕН МОМЕНТ: Ако данните са невалидни (ModelState.IsValid е false), 
        // контролерът връща потребителя към формата.
        // Тук ТРЯБВА отново да напълним списъка, за да не гърми ViewBag в View-то!
        //var tattoos = _context.TattooModels.ToList();
        //    ViewBag.TattooList = new SelectList(tattoos, "Id", "Name", booking.TattooModelId);

        //    return View(booking);
        //}
        //public async Task<IActionResult> Create([Bind("Id,BookingDate,TattooModelId,SuggestedSize,BodyPart")] Booking booking)
        //{
        //    // 1. Взимаме ID-то на текущо логнатия потребител (Client)
        //    var userId = _userManager.GetUserId(User);

        //    // 2. Ръчно го присвояваме на резервацията
        //    booking.ClientId = userId;

        //    // Махаме ClientId от проверката на ModelState, защото го попълваме ръчно
        //    ModelState.Remove("ClientId");
        //    ModelState.Remove("Client");

        //    if (ModelState.IsValid)
        //    {
        //        _context.Add(booking);
        //        await _context.SaveChangesAsync(); // Тук вече няма да гърми
        //        return RedirectToAction(nameof(Index));
        //    }

        //    ViewData["TattooModelId"] = new SelectList(_context.TattooModels, "Id", "Name", booking.TattooModelId);
        //    return View(booking);
        //}

        // GET: Bookings/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = _context.Bookings.Find(id);
            if (booking == null)
            {
                return NotFound();
            }

            // Populate the SelectList for TattooModelId
            ViewBag.TattooModelId = _context.TattooModels
                .Select(tm => new SelectListItem
                {
                    Value = tm.ID.ToString(),
                    Text = tm.Name // Adjust property names as needed
                })
                .ToList();

            return View(booking);
        }

        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var booking = await _context.Bookings.FindAsync(id);
        //    if (booking == null)
        //    {
        //        return NotFound();
        //    }
        //    ViewData["TattooModelID"] = new SelectList(_context.TattooModels, "ID", "ID", booking.TattooModelId);
        //    return View(booking);
        //}

        // POST: Bookings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Notes,CilentID,TattooModelID,TimeBooking,CreateOn")] Booking booking)
        {
            if (id != booking.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["TattooModelID"] = new SelectList(_context.TattooModels, "ID", "ID", booking.TattooModelId);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.TattooModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.Id == id);
        }
    }
}
