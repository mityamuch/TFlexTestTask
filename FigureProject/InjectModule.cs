using FigureProject.Application.ApplicationLayer;
using FigureProject.Application.Domain;
using FigureProject.DAL;
using FigureProject.Infrastructure.Adapters.Presenters;
using Ninject.Modules;

namespace FigureProject;

public sealed class InjectModule : NinjectModule
{
    public override void Load()
    {
        Bind<ICanvasRepository>().To<CanvasRepository>().InSingletonScope();
        Bind<IOpenCanvasService>().To<OpenCanvasService>().InSingletonScope();
        Bind<IRestoreExampleService>().To<RestoreExampleService>().InSingletonScope();
        Bind<IAddFigureService>().To<AddFigureService>().InSingletonScope();
        Bind<ISelectFigureAtService>().To<SelectFigureAtService>().InSingletonScope();
        Bind<IMoveFigureService>().To<MoveFigureService>().InSingletonScope();
        Bind<IChangeFigureSizeService>().To<ChangeFigureSizeService>().InSingletonScope();
        Bind<IChangeFigureHeightService>().To<ChangeFigureHeightService>().InSingletonScope();
        Bind<IChangeFigureColorService>().To<ChangeFigureColorService>().InSingletonScope();
        Bind<IRemoveFigureService>().To<RemoveFigureService>().InSingletonScope();
        Bind<MainPresenter>().ToSelf().InSingletonScope();
    }
}
