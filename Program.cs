using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;

namespace TodoListApp;

/// <summary>
/// Start point for the App
/// </summary>
class Program
{
    public static void Main(string[] args)
    {
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
    
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}

public class App : Application
    {
        public override void Initialize()
        {
            //AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new TodoAppWindow();
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
