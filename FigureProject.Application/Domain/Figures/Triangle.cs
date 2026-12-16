namespace FigureProject.Application.Domain.Figures;

public sealed class Triangle(int baseLength, int height) : Figure(baseLength, height), IHeightAdjustable
{
    private int BaseLength => Width;

    public override Triangle Resize(int primarySize) => new(primarySize, Height);

    public Figure WithHeight(int height) => new Triangle(BaseLength, height);

    public override double Area => 0.5 * BaseLength * Height;

    public override double Perimeter => BaseLength + 2 * double.Hypot(BaseLength / 2.0, Height);

    protected override bool ContainsCore(double x, double y) =>
        Math.Abs(x - BaseLength / 2.0) <= y * BaseLength / (2 * (double)Height);
}
