using Microsoft.EntityFrameworkCore;
using ScanidSystem.Controllers;
using ScanidSystem.DBContext;
using ScanidSystem.IRepository;
using ScanidSystem.IService;
using ScanidSystem.Models;
using ScanidSystem.Services;

namespace ScanidSystem.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // DbContext
            services.AddDbContext<ApplicationDBContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("ERPDB")));

            // Infrastructure
            services.AddScoped<ISqlConnectionFactory, SqlConnectionFactory>();

            // Auth / OTP
            services.AddScoped<IOtpService, OtpService>();
            services.AddScoped<IOtpRepository, OtpRepository>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IEmailService, EmailService>();

            // Repositories
            services.AddScoped<ISchoolRepository, SchoolRepository>();
            services.AddScoped<ICompanyStaffRepository, CompanyStaffRepository>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IChatRepository, ChatRepository>();
            services.AddScoped<IChatService, ChatService>();
            services.AddScoped<ISectionRepository, SectionRepository>();
            services.AddScoped<ISectionService, SectionService>();
            
            // Logging
            services.AddScoped<I_errorLogger, _errorLogger>();

            return services;
        }
    }
}
