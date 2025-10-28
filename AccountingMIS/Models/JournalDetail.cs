using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountingMIS.Models
{
    public class JournalDetail
    {
        [Key]
        public int JournalDetailId { get; set; }
        public double Debit { get; set; }
        public double Credit { get; set; }
        public string Description { get; set; }

        public int JournalId { get; set; }

        [ForeignKey("JournalId")]
        public Journal Journal { get; set; }

        public int AcountInfoId { get; set; }

        [ForeignKey("AccountInfoId")]
        public AccountInfo AccountInfo { get; set; }
    }

}
