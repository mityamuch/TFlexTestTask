using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace FigureProject;

public sealed class App : Avalonia.Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var root = new CompositionRoot();
            desktop.Exit += (_, _) => root.Dispose();
            desktop.MainWindow = root.CreateWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
