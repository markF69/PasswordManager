using Microsoft.EntityFrameworkCore;
using PasswordManager.Data;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace PasswordManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ServiceProvider? _serviceProvider; // di container
        private IDbContextFactory<PasswordManagerDbContext> _contextFactory = null!;

        internal static IDbContextFactory<PasswordManagerDbContext> GetContextFactory()
        {
            return ((App)Current)._contextFactory;
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var dbPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PasswordManager.db");
            var services = new ServiceCollection();
            services.AddDbContextFactory<PasswordManagerDbContext>(options => options.UseSqlite($"Data Source={dbPath}"));

            _serviceProvider = services.BuildServiceProvider();
            _contextFactory = _serviceProvider.GetRequiredService<IDbContextFactory<PasswordManagerDbContext>>();
            using (var db = _contextFactory.CreateDbContext())
            {
                db.Database.Migrate();
            }

            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);
            _serviceProvider?.Dispose();
        }
    }

}
