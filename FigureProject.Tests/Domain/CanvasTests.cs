using FigureProject.Application.Domain;

namespace FigureProject.Tests.Domain;

[TestFixture]
internal sealed class CanvasTests
{
    [Test]
    public void Edit_PreservesCanvasIdentityAndDrawingOrder()
    {
        var canvas = new Canvas();
        var lower = canvas.AddFigure(new Square(30), FigureColor.Blue, 0, 0);

        var upper = canvas.Edit(draft =>
        {
            Assert.That(draft.Id, Is.EqualTo(canvas.Id));
            return draft.AddFigure(new Circle(15), FigureColor.Rose, 0, 0);
        });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(canvas.Figures, Is.EqualTo([lower, upper]));
            Assert.That(canvas.FindFigureAt(15, 15), Is.EqualTo(upper));
        }
    }

    [Test]
    public void Figures_WhenCanvasChanges_PreviouslyReadListRemainsUnchanged()
    {
        var canvas = new Canvas();
        var figure = canvas.AddFigure(new Circle(15), FigureColor.Orange);
        var previousFigures = canvas.Figures;

        canvas.ResizeFigure(figure.Id, 30);
        canvas.ChangeFigureColor(figure.Id, FigureColor.Mint);

        Assert.That(previousFigures.Single(), Is.SameAs(figure));
    }

    [Test]
    public void AddFigure_WhenAddingSameShapeTwice_UsesDistinctIdsAndPositions()
    {
        var canvas = new Canvas();
        var shape = new Square(50);

        var first = canvas.AddFigure(shape, FigureColor.Mint);
        var second = canvas.AddFigure(shape, FigureColor.Mint);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(first.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(second.Id, Is.Not.EqualTo(first.Id));
            Assert.That((second.X, second.Y), Is.Not.EqualTo((first.X, first.Y)));
            Assert.That(canvas.Figures, Is.EqualTo([first, second]));
        }
    }

    [Test]
    public void ResizeFigure_WhenTwoPlacementsShareGeometry_ChangesOnlyRequestedPlacement()
    {
        var canvas = new Canvas();
        var circle = new Circle(20);
        var first = canvas.AddFigure(circle, FigureColor.Mint, 10, 10);
        var second = canvas.AddFigure(circle, FigureColor.Blue, 100, 100);

        canvas.ResizeFigure(first.Id, 35);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(canvas.GetFigure(first.Id).Shape.PrimarySize, Is.EqualTo(35));
            Assert.That(canvas.GetFigure(second.Id), Is.SameAs(second));
            Assert.That(second.Shape, Is.SameAs(circle));
            Assert.That(circle.Radius, Is.EqualTo(20));
        }
    }

    [TestCase(Canvas.Width + 1, 1)]
    [TestCase(1, Canvas.Height + 1)]
    public void AddFigure_WhenShapeExceedsCanvas_LeavesCanvasEmpty(int width, int height)
    {
        var canvas = new Canvas();

        Assert.That(() => canvas.AddFigure(new Rectangle(width, height), FigureColor.Blue),
            Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(canvas.Figures, Is.Empty);
    }

    [TestCase(40, 35, 40, 35)]
    [TestCase(-25, 1000, 0, Canvas.Height - 30)]
    [TestCase(1000, -25, Canvas.Width - 50, 0)]
    public void MoveFigure_KeepsEntireFigureInsideCanvas(int x, int y, int expectedX, int expectedY)
    {
        var canvas = new Canvas();
        var original = canvas.AddFigure(new Rectangle(50, 30), FigureColor.Rose, 10, 10);

        var moved = canvas.MoveFigure(original.Id, x, y);

        using (Assert.EnterMultipleScope())
        {
            Assert.That((moved.X, moved.Y), Is.EqualTo((expectedX, expectedY)));
            Assert.That(moved.Id, Is.EqualTo(original.Id));
            Assert.That(moved.Shape, Is.SameAs(original.Shape));
            Assert.That(moved.Color, Is.EqualTo(original.Color));
        }
    }

    [Test]
    public void ResizeFigure_WhenGrowingAtCanvasEdge_AdjustsPositionAndPreservesType()
    {
        var canvas = new Canvas();
        var original = canvas.AddFigure(new Square(10), FigureColor.Mint, Canvas.Width - 10, Canvas.Height - 10);

        var resized = canvas.ResizeFigure(original.Id, 50);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(resized.Shape, Is.TypeOf<Square>());
            Assert.That((resized.Shape.Width, resized.Shape.Height), Is.EqualTo((50, 50)));
            Assert.That((resized.X, resized.Y), Is.EqualTo((Canvas.Width - 50, Canvas.Height - 50)));
            Assert.That(resized.Id, Is.EqualTo(original.Id));
        }
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(Canvas.Height / 2 + 1)]
    public void ResizeFigure_WhenRadiusIsInvalid_PreservesOriginal(int radius)
    {
        var canvas = new Canvas();
        var original = canvas.AddFigure(new Circle(10), FigureColor.Mint);

        Assert.That(() => canvas.ResizeFigure(original.Id, radius), Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(canvas.GetFigure(original.Id), Is.SameAs(original));
    }

    [Test]
    public void ChangeFigureHeight_ForCircleAndSquare_RejectsChange()
    {
        var canvas = new Canvas();
        var circle = canvas.AddFigure(new Circle(10), FigureColor.Blue);
        var square = canvas.AddFigure(new Square(20), FigureColor.Mint);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(() => canvas.ChangeFigureHeight(circle.Id, 30), Throws.InvalidOperationException);
            Assert.That(() => canvas.ChangeFigureHeight(square.Id, 30), Throws.InvalidOperationException);
            Assert.That(canvas.Figures, Is.EqualTo([circle, square]));
        }
    }

    [Test]
    public void ChangeFigureHeight_AtBottomEdge_MovesFigureUpAndPreservesLayer()
    {
        var canvas = new Canvas();
        var lower = canvas.AddFigure(new Rectangle(20, 10), FigureColor.Blue, 15, Canvas.Height - 10);
        var upper = canvas.AddFigure(new Circle(10), FigureColor.Mint);

        var resized = canvas.ChangeFigureHeight(lower.Id, 40);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(resized.Id, Is.EqualTo(lower.Id));
            Assert.That((resized.X, resized.Y), Is.EqualTo((15, Canvas.Height - 40)));
            Assert.That(canvas.Figures, Is.EqualTo([resized, upper]));
        }
    }

    [Test]
    public void ChangeFigureColor_PreservesGeometryAndDrawingOrder()
    {
        var canvas = new Canvas();
        var first = canvas.AddFigure(new Triangle(15, 20), FigureColor.Mint);
        var second = canvas.AddFigure(new Square(15), FigureColor.Rose);

        var updated = canvas.ChangeFigureColor(first.Id, FigureColor.Blue);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(updated, Is.EqualTo(first with { Color = FigureColor.Blue }));
            Assert.That(canvas.Figures, Is.EqualTo([updated, second]));
        }
    }

    [Test]
    public void FindFigureAt_WhenShapesOverlap_UsesDrawingOrderAndOutline()
    {
        var canvas = new Canvas();
        var bottom = canvas.AddFigure(new Square(40), FigureColor.Blue, 10, 10);
        var top = canvas.AddFigure(new Circle(20), FigureColor.Mint, 10, 10);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(canvas.FindFigureAt(30, 30), Is.SameAs(top));
            Assert.That(canvas.FindFigureAt(10, 10), Is.SameAs(bottom));
            Assert.That(canvas.FindFigureAt(5, 5), Is.Null);
        }
    }

    [Test]
    public void RemoveFigure_WhenMiddleLayerIsRemoved_NewFigureGoesOnTop()
    {
        var canvas = new Canvas();
        var first = canvas.AddFigure(new Square(20), FigureColor.Blue, 0, 0);
        var middle = canvas.AddFigure(new Square(20), FigureColor.Mint, 0, 0);
        var last = canvas.AddFigure(new Square(20), FigureColor.Rose, 0, 0);
        var previousFigures = canvas.Figures;

        var removed = canvas.RemoveFigure(middle.Id);
        var added = canvas.AddFigure(new Square(20), FigureColor.Graphite, 0, 0);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(removed, Is.SameAs(middle));
            Assert.That(canvas.Figures, Is.EqualTo([first, last, added]));
            Assert.That(canvas.FindFigureAt(10, 10), Is.SameAs(added));
            Assert.That(previousFigures, Is.EqualTo([first, middle, last]));
        }
    }

    [Test]
    public void RemoveFigure_WhenIdIsUnknown_LeavesCanvasUnchanged()
    {
        var canvas = new Canvas();
        var figure = canvas.AddFigure(new Square(10), FigureColor.Blue);

        Assert.That(() => canvas.RemoveFigure(Guid.NewGuid()), Throws.TypeOf<KeyNotFoundException>());
        Assert.That(canvas.Figures.Single(), Is.SameAs(figure));
    }

    [Test]
    public void RestoreExample_ReplacesContentsAndPreservesCanvasId()
    {
        var canvas = new Canvas();
        var id = canvas.Id;
        var original = canvas.AddFigure(new Square(10), FigureColor.Rose);

        canvas.RestoreExample();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(canvas.Id, Is.EqualTo(id));
            Assert.That(canvas.Figures, Does.Not.Contain(original));
            Assert.That(canvas.Figures.Select(item => item.Id), Is.Unique);
            Assert.That(canvas.Figures.Select(item => item.Shape.GetType()),
                Is.EqualTo([typeof(Circle), typeof(Rectangle), typeof(Triangle), typeof(Square)]));
        }
    }
}
