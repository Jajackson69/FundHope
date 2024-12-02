using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FundHopeBLL.Interface;
using System;
using System.ComponentModel.DataAnnotations;

public class RegisterModel : PageModel
{
    private readonly IUserService _userService;

    [BindProperty]
    [Required(ErrorMessage = "Username is required.")]
    [MinLength(4, ErrorMessage = "Username must be at least 4 characters long.")]
    public string Username { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 7, ErrorMessage = "Password must be at least 7 characters long.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*])[A-Za-z\d!@#$%^&*]{7,}$",
        ErrorMessage = "Password must contain at least 1 uppercase letter, 1 lowercase letter, 1 digit, and 1 special character.")]
    public string Password { get; set; }

    public RegisterModel(IUserService userService)
    {
        _userService = userService;
    }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (ModelState.IsValid)
        {
            try
            {
                // Attempt to register the user
                bool registered = _userService.RegisterUser(Username, Password, Email);

                if (registered)
                {
                    
                    TempData["SuccessMessage"] = "Registration successful! You can now log in.";
                    return RedirectToPage("/Login");
                }
                else
                {
                    // If user already exists
                    ModelState.AddModelError(string.Empty, "User already exists.");
                }
            }
            catch (Exception ex)
            {
                // Handle any unexpected exceptions 
                ModelState.AddModelError(string.Empty, $"An error occurred, be sure to use an email that does not have an account already or a username that does not exist.");
            }
        }
        return Page();
    }
}
