using Collections.Models;
using System.Globalization;

namespace Collections.Converters
{
    // Kolor stanu fizycznego
    public class ConditionToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ItemCondition condition)
            {
                return condition switch
                {
                    ItemCondition.Idealny => Color.FromArgb("#2ECC71"),
                    ItemCondition.Sredni => Color.FromArgb("#F39C12"),
                    ItemCondition.Zly => Color.FromArgb("#E74C3C"),
                    _ => Color.FromArgb("#BDC3C7")
                };
            }
            return Color.FromArgb("#BDC3C7");
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

    public class ConditionToLabelConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ItemCondition c)
                return c switch
                {
                    ItemCondition.Idealny => "Idealny",
                    ItemCondition.Sredni => "Średni",
                    ItemCondition.Zly => "Zły",
                    _ => ""
                };
            return "";
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

    // Kolor statusu handlowego
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ItemStatus status)
            {
                return status switch
                {
                    ItemStatus.Posiadam => Color.FromArgb("#3498DB"),
                    ItemStatus.NaSprzedaz => Color.FromArgb("#E8721F"),
                    ItemStatus.Sprzedany => Color.FromArgb("#95A5A6"),
                    ItemStatus.ChceKupic => Color.FromArgb("#9B59B6"),
                    _ => Color.FromArgb("#BDC3C7")
                };
            }
            return Color.FromArgb("#BDC3C7");
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

    public class StatusToLabelConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ItemStatus s)
                return s switch
                {
                    ItemStatus.Posiadam => "Posiadam",
                    ItemStatus.NaSprzedaz => "Na sprzedaż",
                    ItemStatus.Sprzedany => "Sprzedany",
                    ItemStatus.ChceKupic => "Chcę kupić",
                    _ => ""
                };
            return "";
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

    public class StatusToOpacityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ItemStatus status && status == ItemStatus.Sprzedany)
                return 0.45;
            return 1.0;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

    public class RatingToStarsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is int r ? $"⭐ {r}/10" : "⭐ -/10";
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

    public class HasImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => !string.IsNullOrEmpty(value as string);
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

    public class NoImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => string.IsNullOrEmpty(value as string);
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}