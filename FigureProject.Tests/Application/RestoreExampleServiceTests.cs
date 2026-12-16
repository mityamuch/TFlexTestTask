using FigureProject.Application.ApplicationLayer;
using FigureProject.Application.Domain;
using Moq;

namespace FigureProject.Tests.Application;

[TestFixture]
internal sealed class RestoreExampleServiceTests
{
    [Test]
    public void Execute_ReplacesExistingFiguresInOneUpdate()
    {
        var canvas = new Canvas();
        var original = canvas.AddFigure(new Square(10), FigureColor.Mint);
        var repository = CanvasRepositoryMock.ForUpdate<IReadOnlyList<PlacedFigure>>(canvas);
        var service = new RestoreExampleService(repository.Object);

        var result = service.Execute();

        repository.Verify(r => r.Update(It.IsAny<Func<Canvas, IReadOnlyList<PlacedFigure>>>()), Times.Once);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result, Is.EqualTo(canvas.Figures));
            Assert.That(result, Does.Not.Contain(original));
            Assert.That(result, Has.Count.EqualTo(4));
        }
    }
}
