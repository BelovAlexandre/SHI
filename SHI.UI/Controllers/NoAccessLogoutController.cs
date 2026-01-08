using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace SHI.UI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class NoAccessLogoutController : ControllerBase
    {
        // GET: api/NoAccessLogout
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            // Redirect to the Access Denied page
            return Redirect("/AccessDenied");
        }
    }
}
