using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountingMIS.Models
{
    public class FinancialStatement
    {
        [Key]
        public int FinancialStatementId { get; set; }

        public DateOnly GeneratedDate { get; set; }
        public string FinancialStatementType { get; set; }
        public string Remarks { get; set; }

        public int FiscalYearId { get; set; }

        [ForeignKey("FiscalYearId")]
        public FiscalYear FiscalYear { get; set; }
    }
}
