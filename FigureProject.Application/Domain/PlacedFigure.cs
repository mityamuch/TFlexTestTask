using FigureProject.Application.Domain.Figures;

namespace FigureProject.Application.Domain;

public sealed record PlacedFigure(Guid Id, Figure Shape, int X, int Y, FigureColor Color)
{
    public bool Contains(double x, double y) => Shape.Contains(x - X, y - Y);
}

public enum FigureColor
{
    Violet,
    Blue,
    Mint,
    Orange,
    Rose,
    Graphite
}
