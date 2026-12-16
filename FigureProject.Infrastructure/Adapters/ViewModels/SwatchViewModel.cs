using CommunityToolkit.Mvvm.ComponentModel;
using FigureProject.Application.Domain;

namespace FigureProject.Infrastructure.Adapters.ViewModels;

public sealed partial class SwatchViewModel(FigureColor color, string name, string hex) : ObservableObject
{
    public FigureColor Color { get; } = color;
    public string Name { get; } = name;
    public string Hex { get; } = hex;

    [ObservableProperty]
    public partial bool IsSelected { get; internal set; }
}
