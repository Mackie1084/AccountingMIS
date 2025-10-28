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
    public class JournalDetailsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JournalDetailsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: JournalDetails
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.JournalDetail.Include(j => j.Journal);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: JournalDetails/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var journalDetail = await _context.JournalDetail
                .Include(j => j.Journal)
                .FirstOrDefaultAsync(m => m.JournalDetailId == id);
            if (journalDetail == null)
            {
                return NotFound();
            }

            return View(journalDetail);
        }

        // GET: JournalDetails/Create
        public IActionResult Create()
        {
            ViewData["JournalId"] = new SelectList(_context.Journal, "JournalId", "JournalId");
            return View();
        }

        // POST: JournalDetails/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("JournalDetailId,Debit,Credit,Description,JournalId,AcountInfoId")] JournalDetail journalDetail)
        {
            if (ModelState.IsValid)
            {
                _context.Add(journalDetail);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["JournalId"] = new SelectList(_context.Journal, "JournalId", "JournalId", journalDetail.JournalId);
            return View(journalDetail);
        }

        // GET: JournalDetails/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var journalDetail = await _context.JournalDetail.FindAsync(id);
            if (journalDetail == null)
            {
                return NotFound();
            }
            ViewData["JournalId"] = new SelectList(_context.Journal, "JournalId", "JournalId", journalDetail.JournalId);
            return View(journalDetail);
        }

        // POST: JournalDetails/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("JournalDetailId,Debit,Credit,Description,JournalId,AcountInfoId")] JournalDetail journalDetail)
        {
            if (id != journalDetail.JournalDetailId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(journalDetail);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JournalDetailExists(journalDetail.JournalDetailId))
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
            ViewData["JournalId"] = new SelectList(_context.Journal, "JournalId", "JournalId", journalDetail.JournalId);
            return View(journalDetail);
        }

        // GET: JournalDetails/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var journalDetail = await _context.JournalDetail
                .Include(j => j.Journal)
                .FirstOrDefaultAsync(m => m.JournalDetailId == id);
            if (journalDetail == null)
            {
                return NotFound();
            }

            return View(journalDetail);
        }

        // POST: JournalDetails/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var journalDetail = await _context.JournalDetail.FindAsync(id);
            if (journalDetail != null)
            {
                _context.JournalDetail.Remove(journalDetail);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JournalDetailExists(int id)
        {
            return _context.JournalDetail.Any(e => e.JournalDetailId == id);
        }
    }
}
