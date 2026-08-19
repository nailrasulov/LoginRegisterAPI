using LoReg.Application.Common;
using LoReg.Application.Interfaces;
using LoReg.Domain.Repositories;
using LoReg.Infrastructure.Email;
using LoReg.Infrastructure.Persistence;
using LoReg.Infrastructure.Persistence.Repositories;
using LoReg.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LoReg.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUserRepository, UserRepository>();  
            services.AddScoped<IGenderRepository, GenderRepository>();      
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();      
            services.AddScoped<ITokenService, JwtTokenService>();
            services.AddScoped<IEmailService, SmtpEmailService>();

            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
            services.Configure<SmtpSettings>(configuration.GetSection("SmtpSettings"));
            services.Configure<FrontendSettings>(configuration.GetSection("FrontendSettings"));

            return services;
        }
    }
}
