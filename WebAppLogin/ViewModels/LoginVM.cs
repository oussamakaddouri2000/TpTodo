using System.ComponentModel.DataAnnotations;

namespace WebAppLogin.ViewModels
{
    public class LoginVM
    {
        [Required]
        public string Username { get; set; }
        [DataType(DataType.Password)]
        [Required]
        public string Password { get; set; }
    }
}
