using System.ComponentModel.DataAnnotations;

namespace AccountingMIS.Models
{
    public class AuditTrail
    {
        [Key]
        public int AuditTrailId { get; set; }
        public string UserId { get; set; }
        public string ActionType { get; set; }
        public string TableName { get; set; }
        public int RecordId { get; set; }
        public DateTime ActionDate { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
    }
}
