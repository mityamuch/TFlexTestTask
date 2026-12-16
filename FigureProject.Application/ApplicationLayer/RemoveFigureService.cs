using FigureProject.Application.Domain;

namespace FigureProject.Application.ApplicationLayer;

/// <summary>
/// Удаляет выбранную фигуру с холста.
/// </summary>
public interface IRemoveFigureService
{
    void Execute(Guid figureId);
}

public sealed class RemoveFigureService(ICanvasRepository repository) : IRemoveFigureService
{
    public void Execute(Guid figureId) =>
        repository.Update(canvas => canvas.RemoveFigure(figureId));
}
