using FigureProject.Application.ApplicationLayer;
using FigureProject.Application.Domain;
using Moq;

namespace FigureProject.Tests.Application;

[TestFixture]
internal sealed class OpenCanvasServiceTests
{
    [Test]
    public void Execute_WhenCanvasIsEmpty_RestoresExample()
    {
        var example = new Canvas();
        example.RestoreExample();
        var repository = Mock.Of<ICanvasRepository>(r => r.Canvas == new Canvas());
        var restore = new Mock<IRestoreExampleService>();
        restore.Setup(s => s.Execute()).Returns(example.Figures);
        var service = new OpenCanvasService(repository, restore.Object);

        var result = service.Execute();

        restore.Verify(s => s.Execute(), Times.Once);
        Assert.That(result, Is.EqualTo(example.Figures));
    }

    [Test]
    public void Execute_WhenFiguresExist_ReturnsThemWithoutRestoringExample()
    {
        var canvas = new Canvas();
        var figure = canvas.AddFigure(new Square(15), FigureColor.Mint);
        var repository = Mock.Of<ICanvasRepository>(r => r.Canvas == canvas);
        var restore = new Mock<IRestoreExampleService>();
        var service = new OpenCanvasService(repository, restore.Object);

        var result = service.Execute();

        restore.Verify(s => s.Execute(), Times.Never);
        Assert.That(result.Single(), Is.SameAs(figure));
    }
}
