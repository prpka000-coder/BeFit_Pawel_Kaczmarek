using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;

namespace BeFit.Controllers
{
    public class ExercisTypesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExercisTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ExercisTypes
        public async Task<IActionResult> Index()
        {
            return View(await _context.ExercisType.ToListAsync());
        }

        // GET: ExercisTypes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exercisType = await _context.ExercisType
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exercisType == null)
            {
                return NotFound();
            }

            return View(exercisType);
        }

        // GET: ExercisTypes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ExercisTypes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name")] ExercisType exercisType)
        {
            if (ModelState.IsValid)
            {
                _context.Add(exercisType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(exercisType);
        }

        // GET: ExercisTypes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exercisType = await _context.ExercisType.FindAsync(id);
            if (exercisType == null)
            {
                return NotFound();
            }
            return View(exercisType);
        }

        // POST: ExercisTypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] ExercisType exercisType)
        {
            if (id != exercisType.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(exercisType);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExercisTypeExists(exercisType.Id))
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
            return View(exercisType);
        }

        // GET: ExercisTypes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exercisType = await _context.ExercisType
                .FirstOrDefaultAsync(m => m.Id == id);
            if (exercisType == null)
            {
                return NotFound();
            }

            return View(exercisType);
        }

        // POST: ExercisTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var exercisType = await _context.ExercisType.FindAsync(id);
            if (exercisType != null)
            {
                _context.ExercisType.Remove(exercisType);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ExercisTypeExists(int id)
        {
            return _context.ExercisType.Any(e => e.Id == id);
        }
    }
}
