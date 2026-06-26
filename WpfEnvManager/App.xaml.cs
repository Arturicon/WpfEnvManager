using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System.Windows;
using WpfEnvManager.Services;
using WpfEnvManager.ViewModels;

namespace WpfEnvManager;

//todo комментарии
//todo визуал


public partial class App : Application
{
    public static IConfiguration Configuration { get; private set; } = null!;
    private ServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

        Configuration = builder.Build();

        Log.Logger = new LoggerConfiguration()
            .WriteTo.File(
                $"logs/test-sms-wpf-app-.log",
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 31,
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
            )
            .CreateLogger();

        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(Configuration);
        services.AddSingleton(Log.Logger);
        services.AddTransient<IEnvService, EnvService>();
        services.AddTransient<ICommentService, CommentService>();
        services.AddTransient<MainViewModel>();
        services.AddTransient<MainWindow>(); 
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Log.CloseAndFlush();
        base.OnExit(e);
    }
}