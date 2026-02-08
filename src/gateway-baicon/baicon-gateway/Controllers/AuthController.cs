using System.Net;
using baicon_jwt.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace baicon_gateway.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthController(IJwtTokenHandler jwtTokenHandler) : Controller
    {
        private readonly IJwtTokenHandler _jwtTokenHandler = jwtTokenHandler;

        [HttpPost("token")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        public IActionResult GetToken()
        {
            var token = _jwtTokenHandler.CreateToken();

            return Ok(token);
        }
    }
}
