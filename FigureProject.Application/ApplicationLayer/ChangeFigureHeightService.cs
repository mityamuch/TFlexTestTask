using FigureProject.Application.Domain;

namespace FigureProject.Application.ApplicationLayer;

/// <summary>
/// Меняет высоту фигуры с сохранением её ширины.
/// </summary>
public interface IChangeFigureHeightService
{
    PlacedFigure Execute(Guid figureId, int height);
}

public sealed class ChangeFigureHeightService(ICanvasRepository repository) : IChangeFigureHeightService
{
    public PlacedFigure Execute(Guid figureId, int height) =>
        repository.Update(canvas => canvas.ChangeFigureHeight(figureId, height));
}
