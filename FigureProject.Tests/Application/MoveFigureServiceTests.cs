using FigureProject.Application.ApplicationLayer;
using FigureProject.Application.Domain;

namespace FigureProject.Tests.Application;

[TestFixture]
internal sealed class MoveFigureServiceTests
{
    [Test]
    public void Execute_MovesRequestedFigureAndReturnsNewPosition()
    {
        var canvas = new Canvas();
        var item = canvas.AddFigure(new Square(20), FigureColor.Blue);
        var repository = CanvasRepositoryMock.ForUpdate<PlacedFigure>(canvas);
        var service = new MoveFigureService(repository.Object);

        var moved = service.Execute(item.Id, 35, 40);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(canvas.GetFigure(item.Id), Is.SameAs(moved));
            Assert.That((moved.X, moved.Y), Is.EqualTo((35, 40)));
        }
    }
}
