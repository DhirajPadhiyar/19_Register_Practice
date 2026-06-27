using System.ComponentModel.DataAnnotations;

namespace _19_Register_Practice.Models
{
    public class RegisterView
    {
        public string UserName { get; set; }
        public string Email {  get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare("Password",ErrorMessage ="password do not match.")]
        public string ConfirmPassword { get; set; }
    }
}
