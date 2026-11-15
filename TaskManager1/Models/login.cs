using Microsoft.AspNetCore.Identity;

namespace TaskManager1.Models
{
    public class LoginViewModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }

       


        public LoginViewModel(string email, string password, bool remeberMe) 
        {
            Email  = email;
            Password = password;
            RememberMe = remeberMe;
        }


    }
}
