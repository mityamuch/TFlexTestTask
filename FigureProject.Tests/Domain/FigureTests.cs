namespace FigureProject.Tests.Domain;

[TestFixture]
internal sealed class FigureTests
{
    [TestCaseSource(nameof(Shapes))]
    public void AreaAndPerimeter_ReturnExpectedValues(Figure shape, double area, double perimeter)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(shape.Area, Is.EqualTo(area).Within(1e-8));
            Assert.That(shape.Perimeter, Is.EqualTo(perimeter).Within(1e-8));
        }
    }

    [TestCase(0)]
    [TestCase(-2)]
    [TestCase(int.MinValue)]
    public void Constructor_WhenSizeIsNonPositive_ThrowsArgumentOutOfRangeException(int size)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(() => new Circle(size), Throws.TypeOf<ArgumentOutOfRangeException>());
            Assert.That(() => new Square(size), Throws.TypeOf<ArgumentOutOfRangeException>());
            Assert.That(() => new Rectangle(size, 1), Throws.TypeOf<ArgumentOutOfRangeException>());
            Assert.That(() => new Rectangle(1, size), Throws.TypeOf<ArgumentOutOfRangeException>());
            Assert.That(() => new Triangle(size, 4), Throws.TypeOf<ArgumentOutOfRangeException>());
            Assert.That(() => new Triangle(4, size), Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }

    [Test]
    public void Circle_WhenDiameterExceedsIntRange_RejectsRadius()
    {
        const int maxRadius = int.MaxValue / 2;
        Assert.That(new Circle(maxRadius).Width, Is.EqualTo(2 * maxRadius));
        Assert.That(() => new Circle(maxRadius + 1), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [TestCaseSource(nameof(ResizeCases))]
    public void Resize_PreservesTypeAndRespectsGeometry(
        Figure shape, int expectedWidth, int expectedHeight)
    {
        var originalSize = (shape.Width, shape.Height);

        var resized = shape.Resize(7);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(resized, Is.TypeOf(shape.GetType()));
            Assert.That(resized.PrimarySize, Is.EqualTo(7));
            Assert.That((resized.Width, resized.Height), Is.EqualTo((expectedWidth, expectedHeight)));
            Assert.That((shape.Width, shape.Height), Is.EqualTo(originalSize));
        }
    }

    private static IEnumerable<TestCaseData> ResizeCases()
    {
        yield return new TestCaseData(new Circle(5), 14, 14);
        yield return new TestCaseData(new Square(4), 7, 7);
        yield return new TestCaseData(new Rectangle(4, 4), 7, 4);
        yield return new TestCaseData(new Triangle(6, 4), 7, 4);
    }

    [TestCaseSource(nameof(AdjustableShapes))]
    public void WithHeight_ChangesOnlyHeightAndPreservesOriginal(Figure shape)
    {
        var adjustable = (IHeightAdjustable)shape;
        var resized = adjustable.WithHeight(11);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(resized, Is.TypeOf(shape.GetType()));
            Assert.That((resized.Width, resized.Height), Is.EqualTo((6, 11)));
            Assert.That(shape.Height, Is.EqualTo(4));
            Assert.That(() => adjustable.WithHeight(0), Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }

    private static IEnumerable<Figure> AdjustableShapes()
    {
        yield return new Rectangle(6, 4);
        yield return new Triangle(6, 4);
    }

    [TestCase(0, 0, true, true)]
    [TestCase(4, 4, true, true)]
    [TestCase(4, 7, false, true)]
    [TestCase(4.01, 2, false, false)]
    [TestCase(1, -0.01, false, false)]
    public void SquareAndRectangle_Contains_IncludesEdges(double x, double y, bool inSquare, bool inRectangle)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(new Square(4).Contains(x, y), Is.EqualTo(inSquare));
            Assert.That(new Rectangle(4, 7).Contains(x, y), Is.EqualTo(inRectangle));
        }
    }

    [TestCase(0, 0, false)]
    [TestCase(5, 0, true)]
    [TestCase(5, 5, true)]
    [TestCase(8, 9, true)]
    [TestCase(8, 9.01, false)]
    [TestCase(10, 5, true)]
    public void Circle_Contains_RespectsCircumference(double x, double y, bool expected) =>
        Assert.That(new Circle(5).Contains(x, y), Is.EqualTo(expected));

    [TestCase(0, 1, false)]
    [TestCase(3, 0, true)]
    [TestCase(1.5, 2, true)]
    [TestCase(4.5, 2, true)]
    [TestCase(4.51, 2, false)]
    [TestCase(6, 4, true)]
    [TestCase(3, 5, false)]
    public void Triangle_Contains_RespectsEdges(double x, double y, bool expected) =>
        Assert.That(new Triangle(6, 4).Contains(x, y), Is.EqualTo(expected));

    [Test]
    public void Triangle_WithOddBase_KeepsApexAtExactCenter()
    {
        Figure triangle = new Triangle(5, 6);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(triangle.Contains(2.5, 0), Is.True);
            Assert.That(triangle.Contains(2, 0), Is.False);
            Assert.That(triangle.Perimeter, Is.EqualTo(18).Within(1e-8));
        }
    }

    private static IEnumerable<TestCaseData> Shapes()
    {
        yield return new TestCaseData(new Circle(5), 25 * Math.PI, 10 * Math.PI);
        yield return new TestCaseData(new Square(4), 16d, 16d);
        yield return new TestCaseData(new Rectangle(4, 7), 28d, 22d);
        yield return new TestCaseData(new Triangle(6, 4), 12d, 16d);
    }
}
