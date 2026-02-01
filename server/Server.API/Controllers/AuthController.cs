using Microsoft.AspNetCore.Mvc;
using Server.BL.Interfaces;
using Server.Common.Resolvers;
using Server.Models.Request.Auth;

namespace Server.API.Controllers
{
    [Route("api/auth/")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthBL _authBL;
        private readonly IResponseResolver _responseResolver;

        public AuthController(IAuthBL authBL, IResponseResolver responseResolver)
        {
            _authBL = authBL;
            _responseResolver = responseResolver;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            return _responseResolver.Resolve(await _authBL.LoginAsync(loginRequest));
        }

        [HttpPost("resetToken")]
        public async Task<IActionResult> SendResetToken([FromBody] SendResetTokenRequest sendResetTokenRequest)
        {
            return _responseResolver.Resolve(await _authBL.SendResetTokenAsync(sendResetTokenRequest));
        }

        [HttpPost("resetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest resetPasswordRequest)
        {
            return _responseResolver.Resolve(await _authBL.ResetPasswordAsync(resetPasswordRequest));
        }
    }
}