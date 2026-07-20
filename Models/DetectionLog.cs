using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SmartVision.Web.Models
{
    public class DetectionLog
    {
        [Key]
        public int LogID { get; set; } //PK
        public string? Label { get; set; }
        public DateTime DetectionTime { get; set; }

        // Foreign key to AppUser
        public int DetectedByID{ get; set; }
        public AppUser? DetectedBy { get; set; }
    }
}
