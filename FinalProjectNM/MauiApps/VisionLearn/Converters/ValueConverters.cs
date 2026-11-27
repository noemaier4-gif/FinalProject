using System.Globalization;
using VisionLearn;

namespace Converters
{
    public class ConfidenceToColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            double confidence = value is double d ? d : 0;

            if (confidence >= AppConfig.HighConfidenceThreshold)
            {
                return Color.FromArgb("#2E9E5B");
            }

            if (confidence >= AppConfig.LowConfidenceThreshold)
            {
                return Color.FromArgb("#E0A100");
            }

            return Color.FromArgb("#D9534F");
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    public class FeedbackToTextConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value switch
            {
                true => "✓ זוהה נכון",
                false => "✗ זיהוי שגוי",
                _ => "ללא משוב"
            };
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    public class NotNullToBoolConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is string s ? !string.IsNullOrWhiteSpace(s) : value is not null;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
