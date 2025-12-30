using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MsCandidate.Application.Interfaces.IRepositories;
using MsCandidate.Application.Interfaces.IServices;
using MsCandidate.Infrastructure.Persistence;
using MsCandidate.Infrastructure.Repositories;
using MsCandidate.Infrastructure.Services;

namespace MsCandidate.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            #region Dapper Implementation
            // Đăng ký DapperContext dạng Singleton (vì nó chỉ giữ chuỗi kết nối)
            //services.AddSingleton<ApplicationDbContext>();

            // Đăng ký các Repository
            //services.AddScoped<ICandidateRepository, CandidateRepository>();

            // Đăng ký các Services
            //services.AddScoped<ICandidateService, CandidateService>();

            //return services;
            #endregion

            #region EF Core Implementation
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            });

            services.AddScoped<ICandidateRepository, CandidateRepository>();
            services.AddScoped<ICandidateService, CandidateService>();

            return services;
            #endregion
        }
    }
}
