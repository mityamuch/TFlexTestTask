using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using FigureProject.Application.Domain.Figures;
using FigureProject.Application.Properties;

namespace FigureProject.Application.Domain;

public interface IReadOnlyCanvas
{
    Guid Id { get; }
    IReadOnlyList<PlacedFigure> Figures { get; }
    PlacedFigure GetFigure(Guid figureId);
    PlacedFigure? FindFigureAt(double x, double y);
}

public sealed class Canvas : IReadOnlyCanvas
{
    public const int Width = 800;

    public const int Height = 560;

    private ImmutableList<PlacedFigure> _figures;

    public Guid Id { get; }

    public IReadOnlyList<PlacedFigure> Figures => _figures;

    public Canvas()
    {
        Id = Guid.NewGuid();
        _figures = [];
    }

    private Canvas(Canvas source)
    {
        Id = source.Id;
        _figures = source._figures;
    }

    public TResult Edit<TResult>(Func<Canvas, TResult> action)
    {
        var draft = new Canvas(this);
        var result = action(draft);
        _figures = draft._figures;
        return result;
    }

    public PlacedFigure AddFigure(Figure shape, FigureColor color)
    {
        var offset = (_figures.Count % 7 - 3) * 18;
        var x = (Width - shape.Width) / 2 + offset;
        var y = (Height - shape.Height) / 2 + offset;
        return AddFigure(shape, color, x, y);
    }

    public PlacedFigure AddFigure(Figure shape, FigureColor color, int x, int y)
    {
        var figure = Fit(new PlacedFigure(Guid.NewGuid(), shape, x, y, color));
        _figures = _figures.Add(figure);
        return figure;
    }

    public PlacedFigure MoveFigure(Guid figureId, int x, int y)
    {
        var figure = GetFigure(figureId);
        return Replace(figure, figure with { X = x, Y = y });
    }

    public PlacedFigure ResizeFigure(Guid figureId, int primarySize)
    {
        var figure = GetFigure(figureId);
        return Replace(figure, figure with { Shape = figure.Shape.Resize(primarySize) });
    }

    public PlacedFigure ChangeFigureHeight(Guid figureId, int height)
    {
        var figure = GetFigure(figureId);
        if (figure.Shape is not IHeightAdjustable shape)
            throw new InvalidOperationException(Resources.HeightNotAdjustable);

        return Replace(figure, figure with { Shape = shape.WithHeight(height) });
    }

    public PlacedFigure ChangeFigureColor(Guid figureId, FigureColor color)
    {
        var figure = GetFigure(figureId);
        return Replace(figure, figure with { Color = color });
    }

    public PlacedFigure RemoveFigure(Guid figureId)
    {
        var figure = GetFigure(figureId);
        _figures = _figures.Remove(figure);
        return figure;
    }

    public PlacedFigure GetFigure(Guid figureId) =>
        _figures.FirstOrDefault(figure => figure.Id == figureId)
        ?? throw new KeyNotFoundException(string.Format(CultureInfo.CurrentCulture,
            CompositeFormat.Parse(Resources.FigureNotFound), figureId));

    public PlacedFigure? FindFigureAt(double x, double y) =>
        _figures.LastOrDefault(figure => figure.Contains(x, y));

    public IReadOnlyList<PlacedFigure> RestoreExample()
    {
        _figures = [];
        AddFigure(new Circle(88), FigureColor.Violet, 156, 76);
        AddFigure(new Rectangle(250, 140), FigureColor.Blue, 418, 94);
        AddFigure(new Triangle(234, 186), FigureColor.Orange, 127, 300);
        AddFigure(new Square(174), FigureColor.Mint, 456, 306);
        return Figures;
    }

    private PlacedFigure Replace(PlacedFigure original, PlacedFigure changed)
    {
        var result = Fit(changed);
        _figures = _figures.Replace(original, result);
        return result;
    }

    private static PlacedFigure Fit(PlacedFigure figure)
    {
        var shape = figure.Shape;
        if (shape.Width > Width || shape.Height > Height)
            throw new ArgumentOutOfRangeException(nameof(figure), Resources.FigureTooLarge);

        return figure with
        {
            X = Math.Clamp(figure.X, 0, Width - shape.Width),
            Y = Math.Clamp(figure.Y, 0, Height - shape.Height)
        };
    }
}
