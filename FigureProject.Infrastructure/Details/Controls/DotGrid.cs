using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace FigureProject.Infrastructure.Details.Controls;

public sealed class DotGrid : Control
{
    private static readonly IBrush Dot = Brush.Parse("#DCE1EC");

    public override void Render(DrawingContext context)
    {
        for (var x = 10; x < Bounds.Width; x += 20)
        {
            for (var y = 10; y < Bounds.Height; y += 20)
                context.DrawEllipse(Dot, null, new Point(x, y), 1, 1);
        }
    }
}
