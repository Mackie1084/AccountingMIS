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
    public class AcountTypesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AcountTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: AcountTypes
        public async Task<IActionResult> Index()
        {
            return View(await _context.AcountType.ToListAsync());
        }

        // GET: AcountTypes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var acountType = await _context.AcountType
                .FirstOrDefaultAsync(m => m.AccountTypeId == id);
            if (acountType == null)
            {
                return NotFound();
            }

            return View(acountType);
        }

        // GET: AcountTypes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: AcountTypes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AccountTypeId,AccountTypeName,Description")] AcountType acountType)
        {
            if (ModelState.IsValid)
            {
                _context.Add(acountType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(acountType);
        }

        // GET: AcountTypes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var acountType = await _context.AcountType.FindAsync(id);
            if (acountType == null)
            {
                return NotFound();
            }
            return View(acountType);
        }

        // POST: AcountTypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AccountTypeId,AccountTypeName,Description")] AcountType acountType)
        {
            if (id != acountType.AccountTypeId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(acountType);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AcountTypeExists(acountType.AccountTypeId))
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
            return View(acountType);
        }

        // GET: AcountTypes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var acountType = await _context.AcountType
                .FirstOrDefaultAsync(m => m.AccountTypeId == id);
            if (acountType == null)
            {
                return NotFound();
            }

            return View(acountType);
        }

        // POST: AcountTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var acountType = await _context.AcountType.FindAsync(id);
            if (acountType != null)
            {
                _context.AcountType.Remove(acountType);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AcountTypeExists(int id)
        {
            return _context.AcountType.Any(e => e.AccountTypeId == id);
        }
    }
}
