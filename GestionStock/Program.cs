namespace GestionBibliotheque
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ---------------------------------------------
            // 1. ACTIVER LA SESSION DANS LES SERVICES
            // ---------------------------------------------
            builder.Services.AddRazorPages();
            builder.Services.AddDistributedMemoryCache(); // obligatoire
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(60);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            // ---------------------------------------------
            // 2. PIPELINE
            // ---------------------------------------------
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
            }

            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            builder.Services.AddDistributedMemoryCache();

            // ---------------------------------------------
            // 3. ACTIVER LA SESSION DANS LE PIPELINE
            // ---------------------------------------------
            app.UseSession(); // doit être AVANT MapRazorPages()

            app.MapRazorPages();

            app.Run();
        }
    }
}
