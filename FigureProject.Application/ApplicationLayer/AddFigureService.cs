using FigureProject.Application.Domain;
using FigureProject.Application.Domain.Figures;

namespace FigureProject.Application.ApplicationLayer;

/// <summary>
/// Добавляет фигуру с панели инструментов рядом с центром холста.
/// </summary>
public interface IAddFigureService
{
    PlacedFigure Execute(Figure shape, FigureColor color);
}

public sealed class AddFigureService(ICanvasRepository repository) : IAddFigureService
{
    public PlacedFigure Execute(Figure shape, FigureColor color) =>
        repository.Update(canvas => canvas.AddFigure(shape, color));
}
