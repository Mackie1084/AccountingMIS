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
    public class LedgersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LedgersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Ledgers
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Ledger.Include(l => l.AccountInfo).Include(l => l.Journal);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Ledgers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ledger = await _context.Ledger
                .Include(l => l.AccountInfo)
                .Include(l => l.Journal)
                .FirstOrDefaultAsync(m => m.LedgerId == id);
            if (ledger == null)
            {
                return NotFound();
            }

            return View(ledger);
        }

        // GET: Ledgers/Create
        public IActionResult Create()
        {
            ViewData["AccountInfoId"] = new SelectList(_context.AccountInfo, "AccountInfoId", "AccountInfoId");
            ViewData["JournalId"] = new SelectList(_context.Journal, "JournalId", "JournalId");
            return View();
        }

        // POST: Ledgers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LedgerId,TransactionDate,Debit,Credit,Balance,AccountInfoId,JournalId")] Ledger ledger)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ledger);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AccountInfoId"] = new SelectList(_context.AccountInfo, "AccountInfoId", "AccountInfoId", ledger.AccountInfoId);
            ViewData["JournalId"] = new SelectList(_context.Journal, "JournalId", "JournalId", ledger.JournalId);
            return View(ledger);
        }

        // GET: Ledgers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ledger = await _context.Ledger.FindAsync(id);
            if (ledger == null)
            {
                return NotFound();
            }
            ViewData["AccountInfoId"] = new SelectList(_context.AccountInfo, "AccountInfoId", "AccountInfoId", ledger.AccountInfoId);
            ViewData["JournalId"] = new SelectList(_context.Journal, "JournalId", "JournalId", ledger.JournalId);
            return View(ledger);
        }

        // POST: Ledgers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LedgerId,TransactionDate,Debit,Credit,Balance,AccountInfoId,JournalId")] Ledger ledger)
        {
            if (id != ledger.LedgerId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ledger);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LedgerExists(ledger.LedgerId))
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
            ViewData["AccountInfoId"] = new SelectList(_context.AccountInfo, "AccountInfoId", "AccountInfoId", ledger.AccountInfoId);
            ViewData["JournalId"] = new SelectList(_context.Journal, "JournalId", "JournalId", ledger.JournalId);
            return View(ledger);
        }

        // GET: Ledgers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ledger = await _context.Ledger
                .Include(l => l.AccountInfo)
                .Include(l => l.Journal)
                .FirstOrDefaultAsync(m => m.LedgerId == id);
            if (ledger == null)
            {
                return NotFound();
            }

            return View(ledger);
        }

        // POST: Ledgers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ledger = await _context.Ledger.FindAsync(id);
            if (ledger != null)
            {
                _context.Ledger.Remove(ledger);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LedgerExists(int id)
        {
            return _context.Ledger.Any(e => e.LedgerId == id);
        }
    }
}
