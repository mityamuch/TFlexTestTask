using FigureProject.Application.Domain;

namespace FigureProject.Application.ApplicationLayer;

/// <summary>
/// Открывает холст и загружает пример при первом запуске.
/// </summary>
public interface IOpenCanvasService
{
    IReadOnlyList<PlacedFigure> Execute();
}

public sealed class OpenCanvasService(
    ICanvasRepository repository,
    IRestoreExampleService restoreExample) : IOpenCanvasService
{
    public IReadOnlyList<PlacedFigure> Execute()
    {
        var figures = repository.Canvas.Figures;
        return figures.Count == 0 ? restoreExample.Execute() : figures;
    }
}
