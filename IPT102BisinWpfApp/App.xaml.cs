using System.IO;
using System.Windows;
using IPT102BisInDomain.Commands;
using IPT102BisInDomain.Queries;
using IPT102BisInFramework.Commands;
using IPT102BisInFramework.Queries;
using IPT102BisInRepository;
using IPT102BisInRepository.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IPT102BisInWpfApp
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;
        public static IConfiguration Configuration { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // CORRECT: Read from appsettings.json file
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            Configuration = builder.Build();

            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();

            // Show the landing page first instead of MainWindow directly
            var landingPage = new LandingPage();
            landingPage.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // CORRECT: Get connection string from configuration
            string connectionString = Configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found in appsettings.json");

            // Repository
            services.AddSingleton<IRepository>(new Repository(connectionString));

            // Queries
            services.AddTransient<IGetResident, GetResident>();

            // Commands
            services.AddTransient<ICreateResident, CreateResident>();
            services.AddTransient<IUpdateResident, UpdateResident>();
            services.AddTransient<IDeleteResident, DeleteResident>();

            // Views
            services.AddTransient<MainWindow>();
        }
    }
}