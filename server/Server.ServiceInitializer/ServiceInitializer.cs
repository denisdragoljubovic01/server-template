using Microsoft.Extensions.DependencyInjection;
using Server.Common.Config;
using Server.DAL.Implementations.Context;
using Server.DAL.Implementations.UnitOfWork;
using Server.DAL.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Server.BL.Interfaces;
using Server.BL.Implementations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Server.ServiceInitializer;
using Server.Common.Services.UserService;
using Server.Common.Services.EmailService;
using Server.Common.Resolvers;

namespace Server.Common
{
    public static class ServiceInitializer
    {
        public static void InitializeServices(this IServiceCollection services)
        {
            InitializeBL(services);
            InitializeDAL(services);
            InitializeOtherServices(services);
        }

        private static void InitializeBL(IServiceCollection services)
        {
            services.AddScoped<IUserBL, UserBL>();
            services.AddScoped<IAuthBL, AuthBL>();
        }

        private static void InitializeDAL(IServiceCollection services)
        {
            
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(ConfigProvider.ConnectionString);
            });
            services.AddTransient<IServerUnitOfWork, ServerUnitOfWork>();
            services.AddScoped<IUnitOfWorkProvider, UnitOfWorkProvider>();
        }

        private static void InitializeOtherServices(IServiceCollection services)
        {
            services.AddAutoMapper(typeof(AutoMapping));  
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ConfigProvider.JwtKey))
                };
            });
            services.AddCors(options =>
            {
                options.AddPolicy(ConfigProvider.AllowedSpecificOrigins,
                    policy =>
                    {
                        policy.WithOrigins(ConfigProvider.AllowUrls).AllowAnyHeader().AllowAnyMethod();
                    });
            });
            services.AddHttpContextAccessor();
            services.AddScoped<IResponseResolver, ResponseResolver>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IUserService, UserService>();
        }
    }
}