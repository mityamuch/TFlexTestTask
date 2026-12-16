using FigureProject.Application.ApplicationLayer;
using FigureProject.Application.Domain;

namespace FigureProject.Tests.Application;

[TestFixture]
internal sealed class ChangeFigureHeightServiceTests
{
    [Test]
    public void Execute_ChangesHeightAndPreservesBaseLength()
    {
        var canvas = new Canvas();
        var item = canvas.AddFigure(new Triangle(20, 10), FigureColor.Mint);
        var repository = CanvasRepositoryMock.ForUpdate<PlacedFigure>(canvas);
        var service = new ChangeFigureHeightService(repository.Object);

        var resized = service.Execute(item.Id, 35);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(canvas.GetFigure(item.Id), Is.SameAs(resized));
            Assert.That((resized.Shape.Width, resized.Shape.Height), Is.EqualTo((20, 35)));
        }
    }
}
