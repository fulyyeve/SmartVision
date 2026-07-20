using System.ComponentModel.DataAnnotations;

namespace SmartVision.Web.Models.ViewModels
{
    public class LogInViewModel
    {
        [Required(ErrorMessage = "Username or mail is mandatory.")]
        public string UserNameOrMail { get; set; } = string.Empty;

        [Required(ErrorMessage ="Password is mandatory.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
