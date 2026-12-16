using FigureProject.Application.Domain;

namespace FigureProject.Application.ApplicationLayer;

/// <summary>
/// Заменяет содержимое холста исходным примером.
/// </summary>
public interface IRestoreExampleService
{
    IReadOnlyList<PlacedFigure> Execute();
}

public sealed class RestoreExampleService(ICanvasRepository repository) : IRestoreExampleService
{
    public IReadOnlyList<PlacedFigure> Execute() =>
        repository.Update(canvas => canvas.RestoreExample());
}
