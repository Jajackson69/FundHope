using FundHopeBLL.User;
using FundHopeShared;
using FundHopeShared.Campaign;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

public class LoginModel : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Username is required.")]
    public string Username { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; }

    private readonly IUserService _userService;

    public LoginModel(IUserService userService)
    {
        _userService = userService;
    }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        
        if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
        {
            ModelState.AddModelError(string.Empty, "Both fields are required.");
            return Page();
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        // check if the user exists
        bool isAuthenticated = _userService.AuthenticateUser(Username, Password);

        if (isAuthenticated)
        {
            HttpContext.Session.SetString("Username", Username);
            HttpContext.Session.SetInt32("UserId", LoggedInUser.UserID);
            HttpContext.Session.SetString(nameof(CampaignCategory.Animals), Username);
            HttpContext.Session.SetString(ClaimTypes.Name, Username);
            return RedirectToPage("/Index");
        }

        // if authentication fails, show custom error message
        ModelState.AddModelError(string.Empty, "Invalid login attempt. Please check your username or password.");
        return Page();
    }


    public IActionResult OnGetLogout()
    {
        HttpContext.Session.Clear(); // Clears all session data
        return RedirectToPage("/Index");
    }
}
