using System.ComponentModel.DataAnnotations;

namespace AccountingMIS.Models
{
    public class FiscalYear
    {
        [Key]
        public int FiscalYearId { get; set; }
        public DateOnly YearStart { get; set; }
        public DateOnly YearEnd { get; set; }
        public string Status { get; set; }

        public ICollection<Journal> Journal { get; set; }
        public ICollection<TrialBalance> TrialBalance { get; set; }

        public ICollection<FinancialStatement> FinancialStatement { get; set; }
    }
}
