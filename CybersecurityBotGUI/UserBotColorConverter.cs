using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CybersecurityBotGUI
{
    public class UserBotColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isUser = (bool)value;
            return isUser ? new SolidColorBrush(Color.FromRgb(0x2A, 0x6E, 0x9F))  // user blue
                          : new SolidColorBrush(Color.FromRgb(0x3E, 0x3E, 0x3E)); // bot dark grey
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}