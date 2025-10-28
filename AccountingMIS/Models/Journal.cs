using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountingMIS.Models
{
    public class Journal
    {
        [Key]
        public int JournalId { get; set; }
        public DateOnly JournalDate { get; set; }
        public string ReferenceNo { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string PostedBy { get; set; }
        public string ApprovedBy { get; set; }
        public int FiscalYearId { get; set; }

        [ForeignKey("FiscalYearId")]
        public FiscalYear FiscalYear { get; set; }


        public ICollection<JournalDetail> JournalDetail { get; set; }
        public ICollection<Ledger> Ledger { get; set; }
        public ICollection<TransactionSource> TranssactionSource { get; set; }
    }
}
