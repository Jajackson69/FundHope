using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FundHopeBLL.Interface;

public class RegisterModel : PageModel
{
    private readonly IUserService _userService;

    [BindProperty]
    public string Username { get; set; }

    [BindProperty]
    public string Email { get; set; }

    [BindProperty]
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
            bool registered = _userService.RegisterUser(Username, Password, Email);
            if (registered)
            {
                TempData["SuccessMessage"] = "Registration successful! You can now log in.";
                return RedirectToPage("/Login");
            }
            else
            {
                ModelState.AddModelError("emk", "User already exists.");
            }
        }
        return Page();
    } //use try and catch to check if user already exits try catch 3 values
}
