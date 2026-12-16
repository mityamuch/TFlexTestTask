using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using FigureProject.Application.Domain;
using FigureProject.Infrastructure.Properties;

namespace FigureProject.Infrastructure.Adapters.ViewModels;

public sealed partial class MainViewModel : ObservableObject
{
    public IReadOnlyList<FigureTool> Tools { get; } = FigureTool.CreateTools();
    public ObservableCollection<FigureViewModel> Figures { get; } = [];

    public IReadOnlyList<SwatchViewModel> Palette { get; } =
    [
        new(FigureColor.Violet, Resources.Violet, "#7758E8"),
        new(FigureColor.Blue, Resources.Blue, "#4795F6"),
        new(FigureColor.Mint, Resources.Mint, "#22B99D"),
        new(FigureColor.Orange, Resources.Orange, "#FF9954"),
        new(FigureColor.Rose, Resources.Rose, "#F15D88"),
        new(FigureColor.Graphite, Resources.Graphite, "#36445C")
    ];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelection))]
    public partial FigureViewModel? Selected { get; internal set; }

    public bool HasSelection => Selected != null;
}
