using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Avalonia.Input;
using FigureProject.Infrastructure.Adapters.Presenters;

namespace FigureProject.Infrastructure.Details.Views;

public partial class MainWindow : Window
{
    public static FuncValueConverter<string, Color> SvgColor { get; } = new(hex => Color.Parse(hex!));

    private Point? _offset;

    public MainWindow() => InitializeComponent();

    private void StartDrag(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is not MainPresenter presenter || !e.GetCurrentPoint(Board).Properties.IsLeftButtonPressed)
            return;

        var point = e.GetPosition(Board);
        presenter.SelectAt(point.X, point.Y);
        if (presenter.ViewModel.Selected?.Current is { } figure)
        {
            _offset = new Point(point.X - figure.X, point.Y - figure.Y);
            e.Pointer.Capture(Board);
        }
    }

    private void Drag(object? sender, PointerEventArgs e)
    {
        if (_offset is not { } offset || DataContext is not MainPresenter presenter)
            return;

        var delta = e.GetPosition(Board) - offset;
        presenter.MoveSelected((int)Math.Round(delta.X), (int)Math.Round(delta.Y));
    }

    private void EndDrag(object? sender, PointerReleasedEventArgs e)
    {
        if (_offset != null)
            e.Pointer.Capture(null);
    }

    private void CaptureLost(object? sender, PointerCaptureLostEventArgs e) => _offset = null;
}
