using FigureProject.Application.Domain;

namespace FigureProject.Application.ApplicationLayer;

/// <summary>
/// Перемещает фигуру на холсте.
/// </summary>
public interface IMoveFigureService
{
    PlacedFigure Execute(Guid figureId, int x, int y);
}

public sealed class MoveFigureService(ICanvasRepository repository) : IMoveFigureService
{
    public PlacedFigure Execute(Guid figureId, int x, int y) =>
        repository.Update(canvas => canvas.MoveFigure(figureId, x, y));
}
