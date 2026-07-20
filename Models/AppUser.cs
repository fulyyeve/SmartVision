using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SmartVision.Web.Models
{
    public class AppUser
    {
        [Key]
        public int UserID { get; set; } //PK
        public string UserMail { get; set; }
        public string UserName { get; set; }
        public string HashedPassword { get; set; }

        // Navigation property: one user can have many detection logs
        public List<DetectionLog> Logs { get; set; } = new();
    }
}
