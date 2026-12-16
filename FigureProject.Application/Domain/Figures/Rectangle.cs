namespace FigureProject.Application.Domain.Figures;

public sealed class Rectangle(int width, int height) : Figure(width, height), IHeightAdjustable
{
    public override Rectangle Resize(int primarySize) => new(primarySize, Height);

    public Figure WithHeight(int height) => new Rectangle(Width, height);

    public override double Area => (double)Width * Height;

    public override double Perimeter => 2.0 * (Width + (double)Height);
}
