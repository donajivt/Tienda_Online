namespace TiendaOnline.Utility
{
    public static class MiddlewareExtensions
    {
        public static void ConfigureMiddleware (this WebApplication app)
        {
            //manejo de excepciones y seguridad
            if (!app.Environment.IsDevelopment ())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts ();
            }
            app.UseHttpsRedirection ();
            app.UseStaticFiles ();
            app.UseRouting ();

            //autenticacion  y autorzacion en el orden correcto
            app.UseAuthentication ();
            app.UseAuthorization ();

            //manejo de errores HHTP
            app.UseStatusCodePagesWithRedirects("/Account/Denied");

            //Configuracion de rutas
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller = Account}/{action=Login}/{id}"
                );
            //carga de archivos estaticos si existen
            app.MapStaticAssets();
        }
    }
}
