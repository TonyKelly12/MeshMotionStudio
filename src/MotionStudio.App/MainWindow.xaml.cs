using System.Windows;
using Wpf.Ui.Controls;

namespace MotionStudio.App;

public partial class MainWindow : FluentWindow
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OpenBvhButton_OnClick(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            "BVH picker and pipeline wiring come next. Point Motion Library at ../motion-library and run tools from Python until this button calls PythonPipelineService.",
            "MeshForge Motion Studio",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}
