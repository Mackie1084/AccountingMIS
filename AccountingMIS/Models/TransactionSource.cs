using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountingMIS.Models
{
    public class TransactionSource
    {
        [Key]
        public int TransactionSourceId { get; set; }
        public string TransactionSourceType { get; set; }
        public string TransactionReferenceNo { get; set; }
        public string Remarks { get; set; }
        public int JournalId { get; set; }

        [ForeignKey("JournalId")]
        public Journal Journal { get; set; }
    }
}
