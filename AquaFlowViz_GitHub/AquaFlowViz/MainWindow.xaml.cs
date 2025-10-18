using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AquaFlowViz.ViewModels;

namespace AquaFlowViz
{
    public partial class MainWindow : Window
    {
        public PlantVM VM => (PlantVM)DataContext;
        public MainWindow()
        {
            InitializeComponent();
            Loaded += (_, __) => VM.Load();
        }
        private void ZoomOut_Click(object sender, RoutedEventArgs e) => VM.Scale -= 0.2;
        private void ZoomReset_Click(object sender, RoutedEventArgs e) => VM.Scale = 1.0;
        private void ZoomIn_Click(object sender, RoutedEventArgs e) => VM.Scale += 0.2;
        private void Reload_Click(object sender, RoutedEventArgs e) => VM.Load();
        private void Node_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is StackPanel sp && sp.DataContext is NodeVM node) VM.Selected = node;
        }
    }
}
