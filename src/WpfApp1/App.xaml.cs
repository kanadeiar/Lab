using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using WpfApp1.ViewModels;
using WpfApp1.Windows;

namespace WpfApp1
{
    public partial class App : Application
    {
        private static IHost _host = default!;
        public static IServiceProvider Provider => _host.Services;

        private async void AppStartup(object sender, StartupEventArgs e)
        {
            var builder = Host.CreateApplicationBuilder();

            builder.Services.AddScoped<MainWindowViewModel>();
            builder.Services.AddSingleton<MainWindow>();

            _host = builder.Build();

            await _host.StartAsync();

            MainWindow mainWindow = Provider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        private async void AppExit(object sender, ExitEventArgs e)
        {
            using (_host)
            {
                await _host.StopAsync();
            }
        }
    }
}
