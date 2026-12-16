namespace FigureProject.Application.Domain.Figures;

public sealed class Square(int side) : Figure(side)
{
    private int Side => Width;

    public override Square Resize(int primarySize) => new(primarySize);

    public override double Area => (double)Side * Side;

    public override double Perimeter => 4.0 * Side;
}
