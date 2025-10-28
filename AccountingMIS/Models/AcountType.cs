using Microsoft.EntityFrameworkCore.Internal;
using System.ComponentModel.DataAnnotations;

namespace AccountingMIS.Models
{
    public class AcountType
    {
        [Key]
        public int AccountTypeId { get; set; }
        public string AccountTypeName { get; set; }
        public string Description { get; set; }

        public ICollection<AccountInfo> AccountInfo {get; set; }
    }
}
