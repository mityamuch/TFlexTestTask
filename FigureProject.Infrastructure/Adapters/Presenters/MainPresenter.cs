using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FigureProject.Application.ApplicationLayer;
using FigureProject.Application.Domain;
using FigureProject.Application.Domain.Figures;
using FigureProject.Infrastructure.Adapters.ViewModels;

namespace FigureProject.Infrastructure.Adapters.Presenters;

public sealed partial class MainPresenter : ObservableObject
{
    private readonly IRestoreExampleService _restoreExample;
    private readonly IAddFigureService _addFigure;
    private readonly ISelectFigureAtService _selectFigureAt;
    private readonly IMoveFigureService _moveFigure;
    private readonly IChangeFigureSizeService _changeFigureSize;
    private readonly IChangeFigureHeightService _changeFigureHeight;
    private readonly IChangeFigureColorService _changeFigureColor;
    private readonly IRemoveFigureService _removeFigure;

    public MainViewModel ViewModel { get; } = new();

    public int SelectedSize
    {
        get => ViewModel.Selected?.Current.Shape.PrimarySize ?? 0;
        set
        {
            if (ViewModel.Selected is not { } item || value == SelectedSize)
                return;

            item.Current = _changeFigureSize.Execute(item.Current.Id, value);
            NotifySelectedDimensionsChanged();
        }
    }

    public bool CanChangeHeight => ViewModel.Selected?.Current.Shape is IHeightAdjustable;

    public int SelectedHeight
    {
        get => ViewModel.Selected?.Current.Shape.Height ?? 0;
        set
        {
            if (ViewModel.Selected is not { } item || !CanChangeHeight || value == SelectedHeight)
                return;

            item.Current = _changeFigureHeight.Execute(item.Current.Id, value);
            OnPropertyChanged();
        }
    }

    public MainPresenter(
        IOpenCanvasService openCanvas,
        IRestoreExampleService restoreExample,
        IAddFigureService addFigure,
        ISelectFigureAtService selectFigureAt,
        IMoveFigureService moveFigure,
        IChangeFigureSizeService changeFigureSize,
        IChangeFigureHeightService changeFigureHeight,
        IChangeFigureColorService changeFigureColor,
        IRemoveFigureService removeFigure)
    {
        _restoreExample = restoreExample;
        _addFigure = addFigure;
        _selectFigureAt = selectFigureAt;
        _moveFigure = moveFigure;
        _changeFigureSize = changeFigureSize;
        _changeFigureHeight = changeFigureHeight;
        _changeFigureColor = changeFigureColor;
        _removeFigure = removeFigure;

        ShowFigures(openCanvas.Execute());
    }

    [RelayCommand]
    private void Reset() => ShowFigures(_restoreExample.Execute());

    private void ShowFigures(IReadOnlyList<PlacedFigure> figures)
    {
        Select(null);
        ViewModel.Figures.Clear();
        foreach (var figure in figures)
            ViewModel.Figures.Add(CreateItem(figure));

        Select(ViewModel.Figures.FirstOrDefault());
    }

    [RelayCommand]
    private void Add(FigureTool tool)
    {
        var figure = _addFigure.Execute(tool.DefaultShape, tool.DefaultColor);
        var item = CreateItem(figure);
        ViewModel.Figures.Add(item);
        Select(item);
    }

    [RelayCommand]
    private void Select(FigureViewModel? item)
    {
        if (ViewModel.Selected is { } previous)
            previous.IsSelected = false;

        ViewModel.Selected = item;
        item?.IsSelected = true;

        OnPropertyChanged(nameof(CanChangeHeight));
        NotifySelectedDimensionsChanged();
        UpdatePalette();
        RemoveCommand.NotifyCanExecuteChanged();
    }

    public void SelectAt(double x, double y)
    {
        var hit = _selectFigureAt.Execute(x, y);
        Select(ViewModel.Figures.FirstOrDefault(item => item.Current.Id == hit?.Id));
    }

    public void MoveSelected(int x, int y)
    {
        if (ViewModel.Selected is { } item)
            item.Current = _moveFigure.Execute(item.Current.Id, x, y);
    }

    private void NotifySelectedDimensionsChanged()
    {
        OnPropertyChanged(nameof(SelectedSize));
        OnPropertyChanged(nameof(SelectedHeight));
    }

    [RelayCommand]
    private void Recolor(SwatchViewModel swatch)
    {
        if (ViewModel.Selected is not { } item)
            return;

        item.Current = _changeFigureColor.Execute(item.Current.Id, swatch.Color);
        item.Fill = swatch.Hex;
        UpdatePalette();
    }

    private bool HasSelection() => ViewModel.HasSelection;

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void Remove()
    {
        if (ViewModel.Selected is not { } item)
            return;

        _removeFigure.Execute(item.Current.Id);
        ViewModel.Figures.Remove(item);
        Select(ViewModel.Figures.LastOrDefault());
    }

    private FigureViewModel CreateItem(PlacedFigure figure) =>
        new(figure,
            ViewModel.Tools.Single(tool => tool.DefaultShape.GetType() == figure.Shape.GetType()),
            ViewModel.Palette.Single(swatch => swatch.Color == figure.Color).Hex);

    private void UpdatePalette()
    {
        foreach (var swatch in ViewModel.Palette)
            swatch.IsSelected = swatch.Color == ViewModel.Selected?.Current.Color;
    }
}
