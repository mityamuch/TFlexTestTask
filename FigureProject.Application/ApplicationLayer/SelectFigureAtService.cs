using FigureProject.Application.Domain;

namespace FigureProject.Application.ApplicationLayer;

/// <summary>
/// Выбирает верхнюю фигуру под указателем с учётом её контура.
/// </summary>
public interface ISelectFigureAtService
{
    PlacedFigure? Execute(double x, double y);
}

public sealed class SelectFigureAtService(ICanvasRepository repository) : ISelectFigureAtService
{
    public PlacedFigure? Execute(double x, double y) => repository.Canvas.FindFigureAt(x, y);
}
