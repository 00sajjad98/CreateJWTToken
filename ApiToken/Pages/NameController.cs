using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using System.Collections;
using System.Linq;

namespace ApiToken.Pages
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class NameController : ControllerBase
    {
        [HttpGet("GetNames")]
        public async Task<IActionResult> GetNames()
        {
            StringValues names;
            Request.Headers.TryGetValue("Authorization", out names);
         var x=   names.First();
            var token = await HttpContext.GetTokenAsync("access_token");
            return Ok(new List<string>() { "sajjad", "bolouki", "Tehran" });
        }
    }
}
