using AutoMapper;
using Server.BL.Interfaces;
using Server.Common.Helpers;
using Server.Models.Entity;
using Server.Models.Request;
using Server.Models.Response;
using Server.UI.Interfaces;

namespace Server.UI.Implementations
{
    public class AuthUI : IAuthUI
    {
        private readonly IAuthBL _authBL;
        private readonly IMapper _mapper;

        public AuthUI(IAuthBL authBL, IMapper mapper)
        {
            _authBL = authBL;
            _mapper = mapper;
        }

        public async Task<Response<LoginResponse>> LoginAsync(LoginRequest loginRequest)
        {
            var user = await _authBL.LoginAsync(loginRequest);

            return new Response<LoginResponse>
            {
                Data = new LoginResponse
                {
                    Token = TokenHelper.CreateToken(user),
                    Email = user.Email,
                    FirstName = user.Firstname,
                    LastName = user.Lastname,
                    Id = user.Id
                }
            };
        }
    } 
}