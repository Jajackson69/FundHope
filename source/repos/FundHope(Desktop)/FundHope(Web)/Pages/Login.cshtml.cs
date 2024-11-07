using FundHopeBLL.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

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
        if (!ModelState.IsValid)
        {
            return Page();
        }

        bool isAuthenticated = _userService.AuthenticateUser(Username, Password);

        if (isAuthenticated)
        {
            HttpContext.Session.SetString("Username", Username);
            return RedirectToPage("/Index");
        }

        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        return Page();
    }
    public IActionResult OnGetLogout()
    {
        HttpContext.Session.Clear(); // Clears all session data
        return RedirectToPage("/Index");
    }

}
