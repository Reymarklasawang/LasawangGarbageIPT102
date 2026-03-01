using Framework.Data;
using Framework.Repositories;
using Framework.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using System.Windows;
using GarbageBinManagement.Views;
using GarbageBinManagement.ViewModels;

namespace GarbageBinManagement
{
    public partial class App : Application
    {
        public static IServiceProvider Services;

        protected override void OnStartup(StartupEventArgs e)
        {
            var collection = new ServiceCollection();

            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            collection.AddSingleton<IConfiguration>(config);

            collection.AddSingleton<AppDbContext>();
            collection.AddSingleton<IGarbageBinRepository, GarbageBinRepository>();
            collection.AddSingleton<IGarbageBinService, GarbageBinService>();

            collection.AddSingleton<MainViewModel>();
            collection.AddSingleton<MainWindow>();

            Services = collection.BuildServiceProvider();

            var window = Services.GetRequiredService<MainWindow>();
            window.DataContext =
                Services.GetRequiredService<MainViewModel>();

            window.Show();
        }
    }
}