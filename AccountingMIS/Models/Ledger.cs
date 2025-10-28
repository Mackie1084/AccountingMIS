using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountingMIS.Models
{
    public class Ledger
    {
        [Key]
        public int LedgerId { get; set; }
        public DateOnly TransactionDate { get; set; }
        public double Debit { get; set; }
        public double Credit { get; set; }
        public double Balance { get; set; }

        public int AccountInfoId { get; set; }

        [ForeignKey("AccountInfoId")]
        public AccountInfo AccountInfo { get; set; }

        public int  JournalId { get; set; }

        [ForeignKey("JournalId")]
        public Journal Journal { get; set; }

    }
}
