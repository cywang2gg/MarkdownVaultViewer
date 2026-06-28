using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using MarkdownVaultViewer.Core.Interfaces;
using MarkdownVaultViewer.Core.Services;
using MarkdownVaultViewer.Infrastructure.FileSystem;
using MarkdownVaultViewer.Infrastructure.Settings;
using MarkdownVaultViewer.Infrastructure.Search;
using MarkdownVaultViewer.Infrastructure.Export;
using MarkdownVaultViewer.App.ViewModels;

namespace MarkdownVaultViewer.App;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;
    
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        
        ConfigureServices();
        
        var mainWindow = _serviceProvider!.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }
    
    private void ConfigureServices()
    {
        var services = new ServiceCollection();
        
        // Core Services
        services.AddSingleton<IMarkdownRenderService, MarkdownRenderService>();
        services.AddSingleton<ILogseqParser, LogseqParser>();
        services.AddSingleton<IObsidianParser, ObsidianParser>();
        
        // Infrastructure Services
        services.AddSingleton<IVaultService, VaultService>();
        services.AddSingleton<SettingsService>();
        services.AddSingleton<SearchService>();
        services.AddSingleton<ExportService>();
        
        // ViewModels
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<BacklinksViewModel>();
        services.AddSingleton<TagsViewModel>();
        services.AddSingleton<SearchViewModel>();
        
        // Views
        services.AddSingleton<MainWindow>();
        
        _serviceProvider = services.BuildServiceProvider();
    }
    
    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.GetRequiredService<SearchService>()?.Close();
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}