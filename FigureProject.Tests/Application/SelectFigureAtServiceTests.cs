using FigureProject.Application.ApplicationLayer;
using FigureProject.Application.Domain;
using Moq;

namespace FigureProject.Tests.Application;

[TestFixture]
internal sealed class SelectFigureAtServiceTests
{
    [Test]
    public void Execute_ReturnsFigureUnderPointerWithoutUpdatingCanvas()
    {
        var canvas = new Canvas();
        var figure = canvas.AddFigure(new Circle(10), FigureColor.Mint, 40, 100);
        var repository = new Mock<ICanvasRepository>(MockBehavior.Strict);
        repository.SetupGet(r => r.Canvas).Returns(canvas);
        var service = new SelectFigureAtService(repository.Object);

        var result = service.Execute(50, 110);

        Assert.That(result, Is.SameAs(figure));
    }
}
