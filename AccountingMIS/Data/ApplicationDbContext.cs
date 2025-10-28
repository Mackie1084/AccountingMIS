using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AccountingMIS.Models;

namespace AccountingMIS.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<AccountingMIS.Models.AccountInfo> AccountInfo { get; set; } = default!;
        public DbSet<AccountingMIS.Models.AcountType> AcountType { get; set; } = default!;
        public DbSet<AccountingMIS.Models.AuditTrail> AuditTrail { get; set; } = default!;
        public DbSet<AccountingMIS.Models.FinancialStatement> FinancialStatement { get; set; } = default!;
        public DbSet<AccountingMIS.Models.FiscalYear> FiscalYear { get; set; } = default!;
        public DbSet<AccountingMIS.Models.Journal> Journal { get; set; } = default!;
        public DbSet<AccountingMIS.Models.JournalDetail> JournalDetail { get; set; } = default!;
        public DbSet<AccountingMIS.Models.Ledger> Ledger { get; set; } = default!;
    }
}
