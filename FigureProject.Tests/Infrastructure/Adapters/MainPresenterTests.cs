using FigureProject.Application.ApplicationLayer;
using FigureProject.Application.Domain;
using FigureProject.Infrastructure.Adapters.Presenters;
using Moq;

namespace FigureProject.Tests.Infrastructure.Adapters;

[TestFixture]
internal sealed class MainPresenterTests
{
    [Test]
    public void SelectAt_WhenPointIsEmpty_ClearsSelectionAndDisablesRemoval()
    {
        var canvas = CreateCanvas();
        var select = new Mock<ISelectFigureAtService>();
        select.Setup(s => s.Execute(0, 0)).Returns((PlacedFigure?)null);
        var presenter = CreatePresenter(canvas, select: select.Object);

        presenter.SelectAt(0, 0);

        select.Verify(s => s.Execute(0, 0), Times.Once);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(presenter.ViewModel.HasSelection, Is.False);
            Assert.That(presenter.ViewModel.Figures.Any(item => item.IsSelected), Is.False);
            Assert.That(presenter.RemoveCommand.CanExecute(null), Is.False);
        }
    }

    [Test]
    public void SelectAt_WhenServiceReturnsFigure_SelectsMatchingItemAndSwatch()
    {
        var canvas = CreateCanvas();
        var hit = canvas.Figures[1];
        var select = Mock.Of<ISelectFigureAtService>(s => s.Execute(105, 105) == hit);
        var presenter = CreatePresenter(canvas, select: select);

        presenter.SelectAt(105, 105);

        var vm = presenter.ViewModel;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(vm.Selected!.Current, Is.SameAs(hit));
            Assert.That(vm.Figures.Single(item => item.IsSelected), Is.SameAs(vm.Selected));
            Assert.That(vm.Palette.Single(swatch => swatch.IsSelected).Color, Is.EqualTo(hit.Color));
        }
    }

    [Test]
    public void SelectedSize_AfterSelectionChanges_ResizesOnlySelectedFigure()
    {
        var canvas = CreateCanvas();
        var resize = new Mock<IChangeFigureSizeService>(MockBehavior.Strict);
        var selected = canvas.Figures[1];
        resize.Setup(s => s.Execute(selected.Id, 35))
            .Returns(() => canvas.ResizeFigure(selected.Id, 35));
        var presenter = CreatePresenter(canvas, resize: resize.Object);
        var vm = presenter.ViewModel;

        presenter.SelectCommand.Execute(vm.Figures[1]);
        presenter.SelectedSize = 35;

        resize.Verify(s => s.Execute(selected.Id, 35), Times.Once);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(vm.Selected!.Current.Shape.Width, Is.EqualTo(35));
            Assert.That(vm.Figures[0].Current.Shape.PrimarySize, Is.EqualTo(10));
            Assert.That(presenter.SelectedSize, Is.EqualTo(35));
            Assert.That(presenter.SelectedHeight, Is.EqualTo(40));
        }
    }

    [Test]
    public void SelectedHeight_ForRectangle_PreservesWidth()
    {
        var canvas = CreateCanvas();
        var rectangle = canvas.Figures[1];
        var changeHeight = new Mock<IChangeFigureHeightService>(MockBehavior.Strict);
        changeHeight.Setup(s => s.Execute(rectangle.Id, 55))
            .Returns(() => canvas.ChangeFigureHeight(rectangle.Id, 55));
        var presenter = CreatePresenter(canvas, changeHeight: changeHeight.Object);
        presenter.SelectCommand.Execute(presenter.ViewModel.Figures[1]);

        presenter.SelectedHeight = 55;
        presenter.SelectedHeight = 55;

        changeHeight.Verify(s => s.Execute(rectangle.Id, 55), Times.Once);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(presenter.SelectedSize, Is.EqualTo(30));
            Assert.That(presenter.SelectedHeight, Is.EqualTo(55));
        }
    }

    [Test]
    public void Resize_WhenHeightIsFixedOrSelectionIsEmpty_IgnoresInput()
    {
        var resize = new Mock<IChangeFigureSizeService>(MockBehavior.Strict);
        var changeHeight = new Mock<IChangeFigureHeightService>(MockBehavior.Strict);
        var presenter = CreatePresenter(CreateCanvas(), resize: resize.Object, changeHeight: changeHeight.Object);

        presenter.SelectedHeight = 50;
        presenter.SelectCommand.Execute(null);
        presenter.SelectedSize = 35;
        presenter.SelectedHeight = 55;

        resize.VerifyNoOtherCalls();
        changeHeight.VerifyNoOtherCalls();
    }

    private static Canvas CreateCanvas()
    {
        var canvas = new Canvas();
        canvas.AddFigure(new Circle(10), FigureColor.Blue, 10, 10);
        canvas.AddFigure(new Rectangle(30, 40), FigureColor.Mint, 100, 100);
        return canvas;
    }

    private static MainPresenter CreatePresenter(Canvas canvas, ISelectFigureAtService? select = null,
        IChangeFigureSizeService? resize = null, IChangeFigureHeightService? changeHeight = null) =>
        new(Mock.Of<IOpenCanvasService>(s => s.Execute() == canvas.Figures),
            Mock.Of<IRestoreExampleService>(), Mock.Of<IAddFigureService>(),
            select ?? Mock.Of<ISelectFigureAtService>(), Mock.Of<IMoveFigureService>(),
            resize ?? Mock.Of<IChangeFigureSizeService>(), changeHeight ?? Mock.Of<IChangeFigureHeightService>(),
            Mock.Of<IChangeFigureColorService>(),
            Mock.Of<IRemoveFigureService>());
}
