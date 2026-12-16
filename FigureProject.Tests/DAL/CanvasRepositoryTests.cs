using FigureProject.Application.Domain;
using FigureProject.DAL;

namespace FigureProject.Tests.DAL;

[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
internal sealed class CanvasRepositoryTests
{
    private readonly CanvasRepository _repository = new();

    [Test]
    public void Canvas_InitiallyIsEmpty()
    {
        Assert.That(_repository.Canvas.Figures, Is.Empty);
    }

    [Test]
    public void Update_MakesResultVisibleThroughExistingReadOnlyCanvas()
    {
        var storedCanvas = _repository.Canvas;

        var added = _repository.Update(canvas => canvas.AddFigure(new Circle(20), FigureColor.Mint));

        Assert.That(storedCanvas.GetFigure(added.Id), Is.SameAs(added));
    }

    [Test]
    public void Update_WhenActionFails_DiscardsAllItsChanges()
    {
        var original = _repository.Update(canvas => canvas.AddFigure(new Square(20), FigureColor.Blue));

        Assert.That(() => _repository.Update(canvas =>
        {
            canvas.RemoveFigure(original.Id);
            return canvas.AddFigure(new Square(Canvas.Height + 1), FigureColor.Rose);
        }), Throws.TypeOf<ArgumentOutOfRangeException>());

        Assert.That(_repository.Canvas.Figures.Single(), Is.SameAs(original));
    }

    [Test]
    public void Update_AfterFailedUpdate_AllowsNextChange()
    {
        var unknownId = Guid.NewGuid();

        Assert.That(() => _repository.Update(canvas => canvas.RemoveFigure(unknownId)),
            Throws.TypeOf<KeyNotFoundException>());

        var added = _repository.Update(canvas => canvas.AddFigure(new Circle(10), FigureColor.Blue));

        Assert.That(_repository.Canvas.Figures.Single(), Is.EqualTo(added));
    }

    [Test]
    public void Update_WhenSeveralChangesSucceed_AppliesThemTogether()
    {
        var figure = _repository.Update(canvas => canvas.AddFigure(new Square(20), FigureColor.Blue, 0, 0));

        var changed = _repository.Update(canvas =>
        {
            canvas.MoveFigure(figure.Id, 10, 25);
            Assert.That(_repository.Canvas.GetFigure(figure.Id), Is.SameAs(figure));
            return canvas.ChangeFigureColor(figure.Id, FigureColor.Mint);
        });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(changed, Is.EqualTo(figure with { X = 10, Y = 25, Color = FigureColor.Mint }));
            Assert.That(_repository.Canvas.GetFigure(figure.Id), Is.SameAs(changed));
        }
    }

    [Test]
    public void Update_WhenDraftIsModifiedLater_LeavesStoredCanvasUnchanged()
    {
        var retained = _repository.Update(canvas => canvas);

        retained.RestoreExample();

        Assert.That(_repository.Canvas.Figures, Is.Empty);
    }

    [Test]
    public void Update_WhenCalledInSequence_PreservesPreviouslyAddedFigures()
    {
        var first = _repository.Update(canvas => canvas.AddFigure(new Circle(10), FigureColor.Blue));
        var second = _repository.Update(canvas => canvas.AddFigure(new Square(20), FigureColor.Mint));

        Assert.That(_repository.Canvas.Figures, Is.EqualTo([first, second]));
    }
}
