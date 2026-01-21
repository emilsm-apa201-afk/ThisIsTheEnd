using System.ComponentModel.DataAnnotations;

namespace NewEvent.ViewModels
{
    public class LoginVm
    {
        [Required(ErrorMessage = "Please enter email."), EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "Please enter password.")]
        public string Password { get; set; }
    }
}
