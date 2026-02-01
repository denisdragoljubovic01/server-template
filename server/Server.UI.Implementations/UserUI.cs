using Server.BL.Interfaces;
using Server.Models.Request;
using Server.UI.Interfaces;
using AutoMapper;
using Server.Models.Entity;

namespace Server.UI.Implementations
{
    public class UserUI : IUserUI
    {
        private readonly IUserBL _userBL;
        private readonly IMapper _mapper;

        public UserUI(IUserBL userBL, IMapper mapper)
        {
            _userBL = userBL;
            _mapper = mapper;
        }

        public async Task<string> AddUserAsync(AddUserRequest addUserRequest)
        {
            return await _userBL.AddUserAsync(_mapper.Map<User>(addUserRequest));
        }
    }
}