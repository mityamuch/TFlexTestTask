using FigureProject.Application.Domain;

namespace FigureProject.Application.ApplicationLayer;

/// <summary>
/// Меняет основной размер фигуры на холсте.
/// </summary>
public interface IChangeFigureSizeService
{
    PlacedFigure Execute(Guid figureId, int primarySize);
}

public sealed class ChangeFigureSizeService(ICanvasRepository repository) : IChangeFigureSizeService
{
    public PlacedFigure Execute(Guid figureId, int primarySize) =>
        repository.Update(canvas => canvas.ResizeFigure(figureId, primarySize));
}
