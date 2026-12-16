namespace FigureProject.Application.Domain;

public interface ICanvasRepository
{
    IReadOnlyCanvas Canvas { get; }

    TResult Update<TResult>(Func<Canvas, TResult> action);
}
