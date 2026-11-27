using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace UnitConversionExample.Wpf
{
    /// <summary>
    /// Displays a numeric value with all significant digits and highlights the digits that no longer agree with a reference value.
    /// </summary>
    public partial class PrecisionValueBox : UserControl
    {
        private static readonly Brush DeviationForeground = CreateFrozenBrush(Color.FromRgb(0xC6, 0x28, 0x28));
        private static readonly Brush DeviationBackground = CreateFrozenBrush(Color.FromRgb(0xFF, 0xE3, 0xE3));
        private static readonly Brush ExactForeground = CreateFrozenBrush(Color.FromRgb(0x2E, 0x7D, 0x32));

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            nameof(Value), typeof(object), typeof(PrecisionValueBox), new PropertyMetadata(null, OnChanged));

        public static readonly DependencyProperty ReferenceProperty = DependencyProperty.Register(
            nameof(Reference), typeof(object), typeof(PrecisionValueBox), new PropertyMetadata(null, OnChanged));

        public static readonly DependencyProperty ReferenceDescriptionProperty = DependencyProperty.Register(
            nameof(ReferenceDescription), typeof(string), typeof(PrecisionValueBox), new PropertyMetadata("reference", OnChanged));

        public static readonly DependencyProperty IsReferenceProperty = DependencyProperty.Register(
            nameof(IsReference), typeof(bool), typeof(PrecisionValueBox), new PropertyMetadata(false, OnChanged));

        public PrecisionValueBox()
        {
            InitializeComponent();
            Update();
        }

        /// <summary>
        /// The value to display. Formattable values are shown with up to 100 significant digits.
        /// </summary>
        public object? Value
        {
            get => GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        /// <summary>
        /// The value to compare against, either a number text or a formattable value.
        /// </summary>
        public object? Reference
        {
            get => GetValue(ReferenceProperty);
            set => SetValue(ReferenceProperty, value);
        }

        /// <summary>
        /// Describes the reference in the tooltip, e.g. "the input value".
        /// </summary>
        public string ReferenceDescription
        {
            get => (string)GetValue(ReferenceDescriptionProperty);
            set => SetValue(ReferenceDescriptionProperty, value);
        }

        /// <summary>
        /// Marks this value as the reference the other values are compared against.
        /// </summary>
        public bool IsReference
        {
            get => (bool)GetValue(IsReferenceProperty);
            set => SetValue(IsReferenceProperty, value);
        }

        private static void OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((PrecisionValueBox)d).Update();

        private static string Format(object? value) => value switch
        {
            null => string.Empty,
            string s => s.Trim(),
            IFormattable f => f.ToString("G100", CultureInfo.InvariantCulture),
            _ => value.ToString() ?? string.Empty,
        };

        private void Update()
        {
            if (ValueParagraph is null)
                return;

            string text = Format(Value);
            string reference = Format(Reference);

            ValueParagraph.Inlines.Clear();
            PrecisionLabel.Foreground = Brushes.Gray;

            if (IsReference || reference.Length == 0 || text.Length == 0)
            {
                bool showReference = IsReference && reference.Length > 0 && text.Length > 0;
                ValueParagraph.Inlines.Add(new Run(text));
                PrecisionLabel.Text = showReference ? "reference" : string.Empty;
                ToolTip = showReference
                    ? CreateToolTip(text, null, $"This value is the {ReferenceDescription} the other values are compared against.")
                    : null;
                return;
            }

            var result = DigitPrecision.Compare(text, reference);
            AddRuns(ValueParagraph.Inlines, text, result);

            string description;
            if (!result.IsComparable)
            {
                PrecisionLabel.Text = "n/a";
                description = $"This value cannot be compared to the {ReferenceDescription} ({reference}).";
            }
            else if (result.IsExact)
            {
                PrecisionLabel.Text = "exact";
                PrecisionLabel.Foreground = ExactForeground;
                description = $"This value exactly equals the {ReferenceDescription} ({reference}).";
            }
            else
            {
                PrecisionLabel.Text = result.AgreeingDigits == 1 ? "1 digit" : $"{result.AgreeingDigits} digits";
                PrecisionLabel.Foreground = DeviationForeground;
                description = $"Agrees with the {ReferenceDescription} ({Shorten(reference)}) to {result.AgreeingDigits} significant digit(s)." +
                    (result.HighlightLength > 0 ? " The highlighted digits deviate because the datatype cannot represent the value more precisely." : string.Empty);
            }

            ToolTip = CreateToolTip(text, result, description);
        }

        private static void AddRuns(InlineCollection inlines, string text, PrecisionResult result)
        {
            if (result.HighlightStart > 0)
            {
                inlines.Add(new Run(text[..result.HighlightStart]));
            }

            if (result.HighlightLength > 0)
            {
                inlines.Add(new Run(text.Substring(result.HighlightStart, result.HighlightLength))
                {
                    Foreground = DeviationForeground,
                    Background = DeviationBackground,
                });
            }

            int end = result.HighlightStart + result.HighlightLength;
            if (end < text.Length)
            {
                inlines.Add(new Run(text[end..]));
            }
        }

        private static ToolTip CreateToolTip(string text, PrecisionResult? result, string description)
        {
            var value = new TextBlock { TextWrapping = TextWrapping.Wrap, FontFamily = new FontFamily("Consolas") };
            if (result is { } r)
            {
                AddRuns(value.Inlines, text, r);
            }
            else
            {
                value.Inlines.Add(new Run(text));
            }

            var panel = new StackPanel { MaxWidth = 600 };
            panel.Children.Add(value);
            panel.Children.Add(new TextBlock { Text = description, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0) });
            return new ToolTip { Content = panel };
        }

        private static string Shorten(string text) => text.Length > 40 ? text[..40] + "…" : text;

        private static Brush CreateFrozenBrush(Color color)
        {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }
    }
}
