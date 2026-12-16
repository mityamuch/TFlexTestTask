using FigureProject.Infrastructure.Adapters.Presenters;
using FigureProject.Infrastructure.Details.Views;
using Ninject;

namespace FigureProject;

public sealed class CompositionRoot : IDisposable
{
    private readonly StandardKernel _kernel = new(new InjectModule());

    public MainWindow CreateWindow() => new() { DataContext = _kernel.Get<MainPresenter>() };

    public void Dispose() => _kernel.Dispose();
}
