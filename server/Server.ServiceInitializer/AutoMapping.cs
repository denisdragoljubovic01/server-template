using AutoMapper;
using Server.Models.Entity;
using Server.Models.Request.Auth;
using Server.Models.Request.User;

namespace Server.ServiceInitializer
{
    public class AutoMapping : Profile
    {
        public AutoMapping() 
        {
            CreateMap<User, AddUserRequest>().ReverseMap();
            CreateMap<User, LoginRequest>().ReverseMap();
        }
    }
}