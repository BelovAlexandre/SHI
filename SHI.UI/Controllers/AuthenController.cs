using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace SHI.UI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenController : ControllerBase
    {
        //api/Authen/Alex465569
        [HttpGet("{refNo}")]
        public async Task<ActionResult<string>> Get(string refNo)
        {
            string[] values = refNo.Split(',').Select(sValue => sValue.Trim()).ToArray();
            string refNoToClaim = values[0].ToString();
            string teamIDToClaim = values[1].ToString();
            string teamNameToClaim = values[2].ToString();

            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, refNoToClaim),
                new Claim(ClaimTypes.Role, teamIDToClaim),
                 new Claim(ClaimTypes.GivenName, teamNameToClaim)
            }, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal).ConfigureAwait(false);
            int teamID = Int32.Parse(teamIDToClaim);

            return Redirect("/default/SHIHome/");
            
        }


    }
}
