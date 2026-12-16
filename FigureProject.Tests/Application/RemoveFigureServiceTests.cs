using FigureProject.Application.ApplicationLayer;
using FigureProject.Application.Domain;

namespace FigureProject.Tests.Application;

[TestFixture]
internal sealed class RemoveFigureServiceTests
{
    [Test]
    public void Execute_RemovesOnlyRequestedFigure()
    {
        var canvas = new Canvas();
        var first = canvas.AddFigure(new Circle(5), FigureColor.Mint);
        var second = canvas.AddFigure(new Circle(10), FigureColor.Blue);
        var repository = CanvasRepositoryMock.ForUpdate<PlacedFigure>(canvas);
        var service = new RemoveFigureService(repository.Object);

        service.Execute(first.Id);

        Assert.That(canvas.Figures.Single(), Is.SameAs(second));
    }
}
