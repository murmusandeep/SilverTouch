using Microsoft.EntityFrameworkCore;
using SilverTouchBLL;
using SilverTouchBLL.Interfaces;
using SilverTouchDAL;
using SilverTouchDAL.Data;
using SilverTouchDAL.Interfaces;

namespace SilverTouch.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<EmployeeDbContext>(opt =>
            {
                opt.UseSqlServer(config.GetConnectionString("sqlConnection"));
            });

            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder => builder
                .WithOrigins("https://localhost:4200", "http://localhost:4200")
                .AllowCredentials()
                .AllowAnyMethod()
                .AllowAnyHeader());
            });

            services.AddScoped<IEmployeeBLL, EmployeeBLL>();
            services.AddScoped<IEmployeeDAL, EmployeeDAL>();

            services.AddScoped<IDepartmentBLL, DepartmentBLL>();
            services.AddScoped<IDepartmentDAL, DepartmentDAL>();

            return services;
        }
    }
}
