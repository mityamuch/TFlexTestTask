using FigureProject.Application.ApplicationLayer;
using FigureProject.Application.Domain;

namespace FigureProject.Tests.Application;

[TestFixture]
internal sealed class ChangeFigureColorServiceTests
{
    [Test]
    public void Execute_ChangesFillOfRequestedFigure()
    {
        var canvas = new Canvas();
        var item = canvas.AddFigure(new Triangle(30, 40), FigureColor.Mint);
        var repository = CanvasRepositoryMock.ForUpdate<PlacedFigure>(canvas);
        var service = new ChangeFigureColorService(repository.Object);

        var updated = service.Execute(item.Id, FigureColor.Blue);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(canvas.GetFigure(item.Id), Is.SameAs(updated));
            Assert.That(updated.Color, Is.EqualTo(FigureColor.Blue));
        }
    }
}
