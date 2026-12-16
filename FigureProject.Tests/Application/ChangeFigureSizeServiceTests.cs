using FigureProject.Application.ApplicationLayer;
using FigureProject.Application.Domain;

namespace FigureProject.Tests.Application;

[TestFixture]
internal sealed class ChangeFigureSizeServiceTests
{
    [Test]
    public void Execute_ResizesRequestedFigureAndReturnsUpdatedShape()
    {
        var canvas = new Canvas();
        var item = canvas.AddFigure(new Rectangle(20, 10), FigureColor.Mint);
        var repository = CanvasRepositoryMock.ForUpdate<PlacedFigure>(canvas);
        var service = new ChangeFigureSizeService(repository.Object);

        var resized = service.Execute(item.Id, 50);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(canvas.GetFigure(item.Id), Is.SameAs(resized));
            Assert.That((resized.Shape.Width, resized.Shape.Height), Is.EqualTo((50, 10)));
        }
    }
}
