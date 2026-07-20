using System.ComponentModel.DataAnnotations;
namespace SmartVision.Web.Models.ViewModels
{
    public class SignUpViewModel
    {
        [Required(ErrorMessage = "User mail is mandatory.")]
        public string UserMail { get; set; } = string.Empty;

        [Required(ErrorMessage = "User name is mandatory.")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is mandatory.")]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 20 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
