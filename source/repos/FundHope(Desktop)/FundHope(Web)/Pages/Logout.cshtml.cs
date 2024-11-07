using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace FundHope_Web_.Pages
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            // clear the session to log out the user
            HttpContext.Session.Clear();

           
            return RedirectToPage("/Login");
        }
    }
}
