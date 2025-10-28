using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountingMIS.Models
{
    public class TrialBalance
    {
        [Key]
        public int TrialBalanceId { get; set; }

        public double TotalDebit { get; set; }
        public double TotalCredit { get; set; }

        public double Balance { get; set; }
        public DateOnly GenerateDate { get; set; }

        public int FiscalYearId { get; set; }

        [ForeignKey("FiscalYearId")]
        public FiscalYear FiscalYear { get; set; }

        public int AccountInfoId { get; set; }

        [ForeignKey("AccountInfoId")]
        public AccountInfo AccountInfo { get; set; }
    }
}
