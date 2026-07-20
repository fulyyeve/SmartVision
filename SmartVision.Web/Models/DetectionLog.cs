using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SmartVision.Web.Models
{
    public class DetectionLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LogID { get; set; } //PK

        [Required]
        [Column(TypeName = "TEXT")]
        public string Label { get; set; }

        [Required]
        [Column(TypeName = "TEXT")]
        public DateTime DetectionTime { get; set; }

        [Required]
        public float Confidence { get; set; }

        //FK to AppUser
        [Required]
        [ForeignKey(nameof(DetectedBy))]
        public int DetectedByID { get; set; }
        public AppUser? DetectedBy { get; set; }
    }
}
