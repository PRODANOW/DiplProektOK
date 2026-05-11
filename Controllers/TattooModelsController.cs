using ASPzaMastilo.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ASPzaMastilo.Controllers
{
    public class TattooModelsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TattooModelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TattooModels
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.TattooModels.Include(t => t.Categories);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: TattooModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // ВАЖНО: Трябва да имаш Microsoft.EntityFrameworkCore в using секцията горе
            var tattooModel = await _context.TattooModels
                .Include(t => t.Categories) // Зарежда категорията
                .FirstOrDefaultAsync(m => m.ID == id);

            if (tattooModel == null)
            {
                return NotFound();
            }

            return View(tattooModel);
        }
        // GET: TattooModels/Create
        public IActionResult Create()
        {
            var categories = _context.Categories.ToList();

            if (categories == null || !categories.Any())
            {
                categories = new List<Category> { new Category { CategoryID = 0, Name = "Няма налични категории" } };
            }

            // ТУК БЕШЕ ГРЕШКАТА: Трябва да е "CategoryID", а не "Id"
            ViewBag.CategoryID = new SelectList(categories, "CategoryID", "Name");

            return View();
        }

        // POST: TattooModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Style,Desc,Size,Price,Date,ImageURL,CategoryID,DateRegister")] TattooModel tattooModel)
        {

            tattooModel.DateRegister = DateTime.Now;
            if (ModelState.IsValid)
            {
                _context.Add(tattooModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryID"] = new SelectList(_context.Categories, "CategoryID", "Name", tattooModel.CategoryID);
            return View(tattooModel);
        }

        // GET: TattooModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tattooModel = await _context.TattooModels.FindAsync(id);
            if (tattooModel == null)
            {
                return NotFound();
            }
            ViewData["CategoryID"] = new SelectList(_context.Categories, "CategoryID", "Name", tattooModel.CategoryID);
            return View(tattooModel);
        }

        // POST: TattooModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Name,Price,Size,ImageURL,CategoryID")] TattooModel tattooModel)
        {
            if (id != tattooModel.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tattooModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TattooModels.Any(e => e.ID == tattooModel.ID))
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

            // Ако има грешка, презареждаме категориите за падащото меню
            ViewData["CategoryID"] = new SelectList(_context.Categories, "CategoryID", "Name", tattooModel.CategoryID);
            return View(tattooModel);
        }

        // GET: TattooModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tattooModel = await _context.TattooModels
                .Include(t => t.Categories)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (tattooModel == null)
            {
                return NotFound();
            }

            return View(tattooModel);
        }

        // POST: TattooModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Find the model in the TattooModels table
            var tattooModel = await _context.TattooModels.FindAsync(id);

            if (tattooModel != null)
            {
                _context.TattooModels.Remove(tattooModel);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TattooModelExists(int id)
        {
            return _context.TattooModels.Any(e => e.ID == id);
        }
    }
}
