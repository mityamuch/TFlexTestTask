using CommunityToolkit.Mvvm.ComponentModel;
using FigureProject.Application.Domain;

namespace FigureProject.Infrastructure.Adapters.ViewModels;

public sealed partial class FigureViewModel : ObservableObject
{
    public FigureViewModel(PlacedFigure figure, FigureTool tool, string fill)
    {
        Tool = tool;
        Current = figure;
        Fill = fill;
    }

    public FigureTool Tool { get; }

    [ObservableProperty]
    public partial PlacedFigure Current { get; internal set; }

    [ObservableProperty]
    public partial string Fill { get; internal set; }

    [ObservableProperty]
    public partial bool IsSelected { get; internal set; }
}
