using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using AquaFlowViz.Models;

namespace AquaFlowViz
{
    public class NullToVisibility : IValueConverter
    {
        public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
            => value == null ? Visibility.Collapsed : Visibility.Visible;
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class BoolToVisibility : IValueConverter
    {
        public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b) return b ? Visibility.Visible : Visibility.Collapsed;
            return Visibility.Collapsed;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class KindToBrush : IValueConverter
    {
        public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ConnectionKind k)
            {
                return k switch
                {
                    ConnectionKind.Main => (Brush)Application.Current.Resources["FlowMain"],
                    ConnectionKind.Permeate => (Brush)Application.Current.Resources["FlowPermeate"],
                    ConnectionKind.Concentrate => (Brush)Application.Current.Resources["FlowConcentrate"],
                    ConnectionKind.Drain => (Brush)Application.Current.Resources["FlowDrain"],
                    _ => Brushes.Gray
                };
            }
            return Brushes.Gray;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
