using FigureProject.Application.Domain;
using FigureProject.Application.Domain.Figures;
using FigureProject.Infrastructure.Properties;

namespace FigureProject.Infrastructure.Adapters.ViewModels;

/// <summary>
/// Описывает кнопку добавления фигуры и подпись её основного размера.
/// </summary>
public sealed record FigureTool(
    string Name, string AddHint, string AssetName, Figure DefaultShape, FigureColor DefaultColor,
    string SizeLabel)
{
    public string IconPath => $"/Assets/Icons/{AssetName}.svg";
    public string FigurePath => $"/Assets/Figures/{AssetName}.svg";

    public static IReadOnlyList<FigureTool> CreateTools() =>
    [
        new(Resources.Circle, Resources.AddCircle, "Circle",
            new Circle(70), FigureColor.Violet, Resources.Radius),
        new(Resources.Square, Resources.AddSquare, "Square",
            new Square(140), FigureColor.Mint, Resources.Side),
        new(Resources.Triangle, Resources.AddTriangle, "Triangle",
            new Triangle(168, 144), FigureColor.Orange, Resources.BaseLength),
        new(Resources.Rectangle, Resources.AddRectangle, "Rectangle",
            new Rectangle(200, 120), FigureColor.Blue, Resources.Width)
    ];
}
