using FigureProject.Application.ApplicationLayer;
using FigureProject.Application.Domain;

namespace FigureProject.Tests.Application;

[TestFixture]
internal sealed class AddFigureServiceTests
{
    [Test]
    public void Execute_AddsRequestedShapeAndColorToCanvas()
    {
        var canvas = new Canvas();
        var repository = CanvasRepositoryMock.ForUpdate<PlacedFigure>(canvas);
        var service = new AddFigureService(repository.Object);
        var shape = new Circle(20);

        var added = service.Execute(shape, FigureColor.Mint);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(canvas.Figures.Single(), Is.SameAs(added));
            Assert.That(added.Shape, Is.SameAs(shape));
            Assert.That(added.Color, Is.EqualTo(FigureColor.Mint));
        }
    }
}
