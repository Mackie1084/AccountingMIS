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
    public class FinancialStatementsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FinancialStatementsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: FinancialStatements
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.FinancialStatement.Include(f => f.FiscalYear);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: FinancialStatements/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var financialStatement = await _context.FinancialStatement
                .Include(f => f.FiscalYear)
                .FirstOrDefaultAsync(m => m.FinancialStatementId == id);
            if (financialStatement == null)
            {
                return NotFound();
            }

            return View(financialStatement);
        }

        // GET: FinancialStatements/Create
        public IActionResult Create()
        {
            ViewData["FiscalYearId"] = new SelectList(_context.Set<FiscalYear>(), "FiscalYearId", "FiscalYearId");
            return View();
        }

        // POST: FinancialStatements/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FinancialStatementId,GeneratedDate,FinancialStatementType,Remarks,FiscalYearId")] FinancialStatement financialStatement)
        {
            if (ModelState.IsValid)
            {
                _context.Add(financialStatement);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["FiscalYearId"] = new SelectList(_context.Set<FiscalYear>(), "FiscalYearId", "FiscalYearId", financialStatement.FiscalYearId);
            return View(financialStatement);
        }

        // GET: FinancialStatements/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var financialStatement = await _context.FinancialStatement.FindAsync(id);
            if (financialStatement == null)
            {
                return NotFound();
            }
            ViewData["FiscalYearId"] = new SelectList(_context.Set<FiscalYear>(), "FiscalYearId", "FiscalYearId", financialStatement.FiscalYearId);
            return View(financialStatement);
        }

        // POST: FinancialStatements/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FinancialStatementId,GeneratedDate,FinancialStatementType,Remarks,FiscalYearId")] FinancialStatement financialStatement)
        {
            if (id != financialStatement.FinancialStatementId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(financialStatement);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FinancialStatementExists(financialStatement.FinancialStatementId))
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
            ViewData["FiscalYearId"] = new SelectList(_context.Set<FiscalYear>(), "FiscalYearId", "FiscalYearId", financialStatement.FiscalYearId);
            return View(financialStatement);
        }

        // GET: FinancialStatements/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var financialStatement = await _context.FinancialStatement
                .Include(f => f.FiscalYear)
                .FirstOrDefaultAsync(m => m.FinancialStatementId == id);
            if (financialStatement == null)
            {
                return NotFound();
            }

            return View(financialStatement);
        }

        // POST: FinancialStatements/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var financialStatement = await _context.FinancialStatement.FindAsync(id);
            if (financialStatement != null)
            {
                _context.FinancialStatement.Remove(financialStatement);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FinancialStatementExists(int id)
        {
            return _context.FinancialStatement.Any(e => e.FinancialStatementId == id);
        }
    }
}
