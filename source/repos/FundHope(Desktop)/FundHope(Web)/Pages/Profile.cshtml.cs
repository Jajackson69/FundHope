using System;
using FundHopeBLL.User;
using FundHopeShared;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;

namespace FundHope_Web_.Pages
{
    public class ProfileModel : PageModel
    {
        private readonly IUserService _userService;

        public ProfileModel(IUserService userService)
        {
            _userService = userService;
        }

        public string Username { get; private set; }
        public string Email { get; private set; }
        public string CreatedAt { get; private set; }

        public void OnGet()
        {
            int userId = LoggedInUser.UserID;

            var user = _userService.GetUserById(userId);
            if (user != null)
            {
                Username = user.Username;
                Email = user.Email;
                CreatedAt = user.CreatedAt.ToLongDateString();
            }
            else
            {
                // Handle case where user is not found
                ModelState.AddModelError(string.Empty, "User not found. Please ensure you are logged in.");
            }
        }
    }
}
