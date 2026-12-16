using FigureProject.Application.Domain;

namespace FigureProject.DAL;

public sealed class CanvasRepository : ICanvasRepository
{
    private readonly Canvas _canvas = new();

    public IReadOnlyCanvas Canvas => _canvas;

    public TResult Update<TResult>(Func<Canvas, TResult> action) => _canvas.Edit(action);
}
