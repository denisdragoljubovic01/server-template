using AutoMapper;
using Server.BL.Interfaces;
using Server.DAL.Interfaces.UnitOfWork;
using Server.Models.Entity;
using Server.Models.Request.Auth;
using Server.Models.Request.User;
using Server.Models.Response;

namespace Server.BL.Implementations
{
    public class UserBL : IUserBL
    {
        private readonly IUnitOfWorkProvider _unitOfWorkProvider;
        private readonly IMapper _mapper;
        private readonly IAuthBL _authBL;

        public UserBL(IUnitOfWorkProvider unitOfWorkProvider, IMapper mapper, IAuthBL authBL)
        {
            _unitOfWorkProvider = unitOfWorkProvider;
            _mapper = mapper;
            _authBL = authBL;
        }

        public async Task<Response<object>> AddUserAsync(AddUserRequest addUserRequest)
        {
            using (var unitOfWork = _unitOfWorkProvider.Begin())
            {
                var user = _mapper.Map<User>(addUserRequest);

                var existsEmail = await unitOfWork.UserDAL.ExistsAsync(x => x.Email == user.Email);

                if (existsEmail)
                {
                    return Response<object>.Fail("Email already exists");
                }

                user.Password = new Guid().ToString();
                user.ResetPasswordToken = new Guid().ToString();

                await unitOfWork.UserDAL.AddAsync(user);
                await unitOfWork.SaveChangesAsync();

                await _authBL.SendResetTokenAsync(new SendResetTokenRequest
                { 
                    Email = user.Email
                });

                return Response<object>.Success(new object(), "User successfully created");
            }
        }
    }
}