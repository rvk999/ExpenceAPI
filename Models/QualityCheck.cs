using System.ComponentModel.DataAnnotations.Schema;
namespace ExpenceAPI.Models

{
    public class QualityCheck
    {
        public int id { get; set; }
        public int ZendeskTicketId { get; set; }
        public  string? SupportAssginee { get; set; }  
        public string? SIGAssignee { get; set; }
        public string? Customer { get; set; }
        public  string? Priority { get; set; }

        public string? Status { get; set; }
        public string ? QcCheckFor { get; set; }
        public string? QcCheckBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        [Column(TypeName = "nvarchar(max)")]
        public string ? Comments { get; set; }
    }
}
