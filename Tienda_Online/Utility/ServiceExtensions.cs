using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;
using TiendaOnline.Filters;

namespace TiendaOnline.Utility
{
    public static class ServiceExtensions
    {
        public static void ConfigureServices(this IServiceCollection services,
            IConfiguration configuration)
        {
            // Add services to the container.
            services.AddControllersWithViews();
            services.AddControllers(options =>
            {
                options.Filters.Add<CustomExceptionFilterAttribute>();

            });
            services.AddHttpContextAccessor();

            //services.AddHttpClient<IAuthServices, AuthServices>()
                //.SetHandlerLifetime(TimeSpan.FromMinutes(5));

            //services.AddTransient<IDataCloudAzure, DataCloudAzure>();
            //services.AddScoped<IBaseService, BaseService>();
            //services.AddScoped<ITokenProvider, TokenProvider>();

            services.Configure<FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = 10 * 1024 * 1024; // 10 MB
            });

            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.ExpireTimeSpan = TimeSpan.FromHours(1);
                    options.LoginPath = "/Account/Login";
                    options.AccessDeniedPath = "/Account/Denied";
                    options.SlidingExpiration = true;

                });
            services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminPolicy", policy =>

                    policy.RequireRole("RoleAdmin"));


            });

        }
    }
}