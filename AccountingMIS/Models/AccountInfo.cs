using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Principal;

namespace AccountingMIS.Models
{
    public class AccountInfo
    {
        [Key]
        public int AccountInfoId { get; set; }
        public string AccountInfoCode { get; set; }
        public string AccountInfoName { get; set; }
        public int ParentAccountId { get; set; }
        public string Description { get; set; }
        public bool isActive { get; set; }

        public int AccountTypeId { get; set; }

        [ForeignKey("AccountTypeId")]
        public AcountType AccountType { get; set; }


        public ICollection<JournalDetail> JournalDetail { get; set; }

        public ICollection<Ledger> Ledger { get; set; }
        public ICollection<TrialBalance> TrialBalance { get; set; }
    }
}
