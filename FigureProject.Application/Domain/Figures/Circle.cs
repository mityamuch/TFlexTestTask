namespace FigureProject.Application.Domain.Figures;

public sealed class Circle(int radius) : Figure(GetDiameter(radius))
{
    public int Radius => Width / 2;

    public override int PrimarySize => Radius;

    public override Circle Resize(int primarySize) => new(primarySize);

    public override double Area => Math.PI * Radius * Radius;

    public override double Perimeter => 2 * Math.PI * Radius;

    protected override bool ContainsCore(double x, double y)
    {
        var dx = x - Radius;
        var dy = y - Radius;
        return dx * dx + dy * dy <= (double)Radius * Radius;
    }

    private static int GetDiameter(int radius)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radius);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(radius, int.MaxValue / 2);
        return 2 * radius;
    }
}
