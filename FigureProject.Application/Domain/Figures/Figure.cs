namespace FigureProject.Application.Domain.Figures;

public interface IHeightAdjustable
{
    Figure WithHeight(int height);
}

public abstract class Figure
{
    protected Figure(int size) : this(size, size) { }

    protected Figure(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        Width = width;
        Height = height;
    }

    public int Width { get; }

    public int Height { get; }

    public virtual int PrimarySize => Width;

    public abstract double Area { get; }

    public abstract double Perimeter { get; }

    public abstract Figure Resize(int primarySize);

    public bool Contains(double x, double y) =>
        x >= 0 && x <= Width && y >= 0 && y <= Height && ContainsCore(x, y);

    protected virtual bool ContainsCore(double x, double y) => true;
}
