using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.BL.Interfaces;
using Server.Common.Attributes;
using Server.Common.Constants;
using Server.Common.Resolvers;
using Server.Models.Request.User;

namespace Server.API.Controllers
{
    [Route("api/user/")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserBL _userBL;
        private readonly IResponseResolver _responseResolver;

        public UserController(IUserBL userBL, IResponseResolver responseResolver)
        {
            _userBL = userBL;
            _responseResolver = responseResolver;
        }

        [HttpPost("add")] 
        [AuthorizeRoles(RoleConstants.Admin, RoleConstants.HR)]
        public async Task<IActionResult> AddUser([FromBody] AddUserRequest addUserRequest)
        {
            return _responseResolver.Resolve(await _userBL.AddUserAsync(addUserRequest));
        }
    }
}