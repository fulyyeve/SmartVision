using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartVision.Web.Models
{
    public class AppUser
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserID { get; set; } // PK, DB-generated

        [Required]
        [MaxLength(256)]
        [Column(TypeName = "TEXT")]
        public string UserMail { get; set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "TEXT")]
        public string UserName { get; set; }

        [Required]
        [MaxLength(512)]
        [Column(TypeName = "TEXT")]
        public string HashedPassword { get; set; }

        // Navigation property
        public List<DetectionLog> Logs { get; set; } = new();
    }
}
