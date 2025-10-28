using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AccountingMIS.Data;
using AccountingMIS.Models;

namespace AccountingMIS.Controllers
{
    public class FiscalYearsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FiscalYearsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FiscalYears
        public async Task<IActionResult> Index()
        {
            return View(await _context.FiscalYear.ToListAsync());
        }

        // GET: FiscalYears/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fiscalYear = await _context.FiscalYear
                .FirstOrDefaultAsync(m => m.FiscalYearId == id);
            if (fiscalYear == null)
            {
                return NotFound();
            }

            return View(fiscalYear);
        }

        // GET: FiscalYears/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: FiscalYears/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FiscalYearId,YearStart,YearEnd,Status")] FiscalYear fiscalYear)
        {
            if (ModelState.IsValid)
            {
                _context.Add(fiscalYear);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(fiscalYear);
        }

        // GET: FiscalYears/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fiscalYear = await _context.FiscalYear.FindAsync(id);
            if (fiscalYear == null)
            {
                return NotFound();
            }
            return View(fiscalYear);
        }

        // POST: FiscalYears/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FiscalYearId,YearStart,YearEnd,Status")] FiscalYear fiscalYear)
        {
            if (id != fiscalYear.FiscalYearId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(fiscalYear);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FiscalYearExists(fiscalYear.FiscalYearId))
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
            return View(fiscalYear);
        }

        // GET: FiscalYears/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fiscalYear = await _context.FiscalYear
                .FirstOrDefaultAsync(m => m.FiscalYearId == id);
            if (fiscalYear == null)
            {
                return NotFound();
            }

            return View(fiscalYear);
        }

        // POST: FiscalYears/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fiscalYear = await _context.FiscalYear.FindAsync(id);
            if (fiscalYear != null)
            {
                _context.FiscalYear.Remove(fiscalYear);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FiscalYearExists(int id)
        {
            return _context.FiscalYear.Any(e => e.FiscalYearId == id);
        }
    }
}
