using Server.BL.Interfaces;
using Server.Common.Config;
using Server.Common.Helpers;
using Server.Common.Services.EmailService;
using Server.DAL.Interfaces.UnitOfWork;
using Server.Models.Request.Auth;
using Server.Models.Response;

namespace Server.BL.Implementations
{
    public class AuthBL: IAuthBL
    {
        private readonly IUnitOfWorkProvider _unitOfWorkProvider;
        private readonly IEmailService _emailService;

        public AuthBL(IUnitOfWorkProvider unitOfWorkProvider, IEmailService emailService)
        {
            _unitOfWorkProvider = unitOfWorkProvider;
            _emailService = emailService;
        }

        public async Task<Response<LoginResponse>> LoginAsync(LoginRequest loginRequest)
        {
            using(var unitOfWork = _unitOfWorkProvider.Begin())
            {
                var user = await unitOfWork.UserDAL.FindFirstOrDefaultBySpecificProperties(x => x.Email == loginRequest.Email);

                if (user == null)
                {
                    return Response<LoginResponse>.Fail("Invalid credentials.");
                }

                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.Password);

                if (!isPasswordValid)
                {
                    return Response<LoginResponse>.Fail("Invalid credentials.");
                }

                return Response<LoginResponse>.Success(
                    new LoginResponse
                    { 
                        Id = user.Id,
                        Token = JwtTokenHelper.CreateToken(user)
                    },
                    "User successfully logged in.");
            }
        }
        public async Task<Response<object>> SendResetTokenAsync(SendResetTokenRequest sendResetTokenRequest)
        {
            using(var unitOfWork = _unitOfWorkProvider.Begin())
            {
                var user = await unitOfWork.UserDAL.FindFirstOrDefaultBySpecificProperties(u => u.Email == sendResetTokenRequest.Email);

                if (user == null)
                {
                    return Response<object>.Fail("User with this email doesn't exist.");
                }

                var newResetToken = Guid.NewGuid().ToString();
                user.ResetPasswordToken = newResetToken;
                user.ResetPasswordExpirationDate = DateTime.UtcNow.AddMinutes(ConfigProvider.ResetPasswordTokenExpirationMinutes);

                string link = ConfigProvider.ResetPasswordLink + "/" + newResetToken.ToString();
                string body = ConfigProvider.ResetPasswordEmailTemplate
                    .Replace("{{UserName}}", user.FirstName + " " + user.LastName)
                    .Replace("{{ResetLink}}", link);

                await _emailService.SendMail(new MailRequest 
                {
                    EmailTo = user.Email,
                    Body = body,
                    Subject = "Reset password request"
                });

                unitOfWork.UserDAL.Update(user);
                await unitOfWork.SaveChangesAsync();

                return Response<object>.Success(new object(), "Email sent for reseting a password");
            }
        }

        public async Task<Response<object>> ResetPasswordAsync(ResetPasswordRequest resetPasswordRequest)
        {
            using(var unitOfWork = _unitOfWorkProvider.Begin())
            {
                var user = await unitOfWork.UserDAL.FindFirstOrDefaultBySpecificProperties(u => !u.IsDeleted &&
                    u.ResetPasswordToken == resetPasswordRequest.Token.ToString());

                if (user == null)
                {
                    return Response<object>.Fail("Invalid link for reseting a password.");
                }

                if(user.ResetPasswordExpirationDate < DateTime.UtcNow)
                {
                    return Response<object>.Fail("Expired link for reseting a password.");
                }

                user.Password = BCrypt.Net.BCrypt.HashPassword(resetPasswordRequest.NewPassword);

                unitOfWork.UserDAL.UpdateForSpecificProperties(user);
                await unitOfWork.SaveChangesAsync();

                return Response<object>.Success(new object(), "Password successfully reset");
            }
        }

    }
}