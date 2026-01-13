using StudyFlow.Models;
using System;

namespace StudyFlow.ViewModels
{
    public class LoginViewModel
    {
        public string? Username { get; set; }
        public string? Password { get; set; }

        public User? Login()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
                return null;

            return new User
            {
                Username = Username,
                UserId = Guid.NewGuid().ToString()[..8],
                AvatarPath = "/Assets/default_user.png"
            };
        }
    }
}
