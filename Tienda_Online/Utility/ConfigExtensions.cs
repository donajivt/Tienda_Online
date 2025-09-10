using System.Runtime.CompilerServices;

namespace TiendaOnline.Utility
{
    public static class ConfigExtensions
    {
        public static void ConfigurateUtilities(this IServiceCollection services,
            IConfiguration configuration)
        {
            Utilities.AuthAPIBase = configuration["ServiceUrls:AuthAPI"];
        }
    }
}
