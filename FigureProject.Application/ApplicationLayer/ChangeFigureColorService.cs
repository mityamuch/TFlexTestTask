using FigureProject.Application.Domain;

namespace FigureProject.Application.ApplicationLayer;

/// <summary>
/// Меняет цвет заливки выбранной фигуры.
/// </summary>
public interface IChangeFigureColorService
{
    PlacedFigure Execute(Guid figureId, FigureColor color);
}

public sealed class ChangeFigureColorService(ICanvasRepository repository) : IChangeFigureColorService
{
    public PlacedFigure Execute(Guid figureId, FigureColor color) =>
        repository.Update(canvas => canvas.ChangeFigureColor(figureId, color));
}
