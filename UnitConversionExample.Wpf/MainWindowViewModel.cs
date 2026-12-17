using CommunityToolkit.Mvvm.ComponentModel;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;

namespace UnitConversionExample.Wpf
{
    internal partial class MainWindowViewModel : ObservableObject, INotifyDataErrorInfo
    {
        private static readonly MethodInfo ParseUnitMethod =
            typeof(MainWindowViewModel).GetMethod(nameof(ParseUnit), BindingFlags.NonPublic | BindingFlags.Static)!;

        private readonly Dictionary<string, string> _errors = [];
        private Func<string, IUnit?>? _parseUnit;

        public MainWindowViewModel()
        {
            Quantities = new ObservableCollection<QuantityList.Quantity>(QuantityList.GetQuantities());
            SelectedQuantity = Quantities[0];
            InputValue = "1";
        }

        public ObservableCollection<QuantityList.Quantity> Quantities { get; }

        [ObservableProperty]
        public partial QuantityList.Quantity SelectedQuantity { get; set; }
        [ObservableProperty]
        public partial LazyCollectionView<IUnit>? InputUnits { get; set; }
        [ObservableProperty]
        public partial LazyCollectionView<IUnit>? OutputUnits { get; set; }
        [ObservableProperty]
        public partial IUnit? SelectedInputUnit { get; set; }
        [ObservableProperty]
        public partial IUnit? SelectedOutputUnit { get; set; }

        /// <summary>
        /// Free-text unit entered (or selected) in the input unit box, e.g. "km/h" or "meter per second".
        /// </summary>
        [ObservableProperty]
        public partial string? InputUnitText { get; set; }

        /// <summary>
        /// Free-text unit entered (or selected) in the output unit box.
        /// </summary>
        [ObservableProperty]
        public partial string? OutputUnitText { get; set; }

        /// <summary>
        /// The unit actually used for the input, either selected from the list or parsed from <see cref="InputUnitText"/>.
        /// </summary>
        [ObservableProperty]
        public partial IUnit? InputUnit { get; set; }

        /// <summary>
        /// The unit actually used for the output, either selected from the list or parsed from <see cref="OutputUnitText"/>.
        /// </summary>
        [ObservableProperty]
        public partial IUnit? OutputUnit { get; set; }
        [ObservableProperty]
        public partial string InputValue { get; set; }
        [ObservableProperty]
        public partial float InputFloat { get; set; }
        [ObservableProperty]
        public partial double InputDouble { get; set; }

        [ObservableProperty]
        public partial Rational32 InputRational32 { get; set; }

        [ObservableProperty]
        public partial Rational64 InputRational64 { get; set; }

        [ObservableProperty]
        public partial Rational128 InputRational128 { get; set; }

        [ObservableProperty]
        public partial Rational256 InputRational256 { get; set; }

        /// <summary>
        /// The input value text the displayed input values were calculated from; the exact value the input datatypes are compared against.
        /// </summary>
        [ObservableProperty]
        public partial string? InputReference { get; set; }

        /// <summary>
        /// The most precise (Rational256) conversion result; the value the output datatypes are compared against.
        /// </summary>
        [ObservableProperty]
        public partial Rational256? OutputReference { get; set; }

        [ObservableProperty]
        public partial float OutputFloat { get; set; }

        [ObservableProperty]
        public partial double OutputDouble { get; set; }

        [ObservableProperty]
        public partial Rational32 OutputRational32 { get; set; }

        [ObservableProperty]
        public partial Rational64 OutputRational64 { get; set; }

        [ObservableProperty]
        public partial Rational128 OutputRational128 { get; set; }

        [ObservableProperty]
        public partial Rational256 OutputRational256 { get; set; }

        partial void OnSelectedQuantityChanged(QuantityList.Quantity oldValue, QuantityList.Quantity newValue)
        {
            var unitType = newValue.EnumerateUnits().First().Metadata.UnitType;
            _parseUnit = ParseUnitMethod.MakeGenericMethod(unitType).CreateDelegate<Func<string, IUnit?>>();

            InputUnits = new LazyCollectionView<IUnit>(newValue.EnumerateUnits());
            OutputUnits = new LazyCollectionView<IUnit>(newValue.EnumerateUnits());

            SelectedInputUnit = null;
            SelectedOutputUnit = null;
            InputUnitText = null;
            OutputUnitText = null;
            InputUnit = null;
            OutputUnit = null;
            SetError(nameof(InputUnitText), null);
            SetError(nameof(OutputUnitText), null);
        }

        partial void OnSelectedInputUnitChanged(IUnit? value)
        {
            if (value is not null)
            {
                SetError(nameof(InputUnitText), null);
                InputUnit = value;
            }
        }

        partial void OnSelectedOutputUnitChanged(IUnit? value)
        {
            if (value is not null)
            {
                SetError(nameof(OutputUnitText), null);
                OutputUnit = value;
            }
        }

        partial void OnInputUnitTextChanged(string? value)
        {
            if (SelectedInputUnit is not null && value == SelectedInputUnit.Name)
            {
                InputUnit = SelectedInputUnit;
                return;
            }

            // The text was typed freely, so it no longer represents the selected list item.
            SelectedInputUnit = null;
            InputUnit = ResolveUnit(value, nameof(InputUnitText));
        }

        partial void OnOutputUnitTextChanged(string? value)
        {
            if (SelectedOutputUnit is not null && value == SelectedOutputUnit.Name)
            {
                OutputUnit = SelectedOutputUnit;
                return;
            }

            // The text was typed freely, so it no longer represents the selected list item.
            SelectedOutputUnit = null;
            OutputUnit = ResolveUnit(value, nameof(OutputUnitText));
        }

        partial void OnInputUnitChanged(IUnit? value)
        {
            CalculateConversion();
        }

        partial void OnOutputUnitChanged(IUnit? value)
        {
            CalculateConversion();
        }

        partial void OnInputValueChanged(string oldValue, string newValue)
        {
            CalculateConversion();
        }

        private IUnit? ResolveUnit(string? text, string propertyName)
        {
            if (string.IsNullOrWhiteSpace(text) || _parseUnit is null)
            {
                SetError(propertyName, null);
                return null;
            }

            var unit = _parseUnit(text);
            SetError(propertyName, unit is null ? $"'{text.Trim()}' is not a known {SelectedQuantity.Name} unit." : null);
            return unit;
        }

        private static IUnit? ParseUnit<TUnit>(string text) where TUnit : IUnit, IParsable<TUnit>
        {
            return TUnit.TryParse(text, CultureInfo.InvariantCulture, out var unit) ? unit : null;
        }

        public bool HasErrors => _errors.Count > 0;

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public IEnumerable GetErrors(string? propertyName)
        {
            return propertyName is not null && _errors.TryGetValue(propertyName, out var error) ? [error] : Array.Empty<string>();
        }

        private void SetError(string propertyName, string? error)
        {
            bool changed = error is null
                ? _errors.Remove(propertyName)
                : !_errors.TryGetValue(propertyName, out var existing) || existing != error;

            if (error is not null)
                _errors[propertyName] = error;

            if (changed)
            {
                ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
                OnPropertyChanged(nameof(HasErrors));
            }
        }

        private void CalculateConversion()
        {
            if (string.IsNullOrWhiteSpace(InputValue) || !float.TryParse(InputValue, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
                return;

            if (InputUnit == null || OutputUnit == null)
                return;

            var qf = SelectedQuantity.Create(float.Parse(InputValue, CultureInfo.InvariantCulture), InputUnit);
            var qd = SelectedQuantity.Create(double.Parse(InputValue, CultureInfo.InvariantCulture), InputUnit);
            var qr32 = SelectedQuantity.Create(Rational32.Parse(InputValue, CultureInfo.InvariantCulture), InputUnit);
            var qr64 = SelectedQuantity.Create(Rational64.Parse(InputValue, CultureInfo.InvariantCulture), InputUnit);
            var qr128 = SelectedQuantity.Create(Rational128.Parse(InputValue, CultureInfo.InvariantCulture), InputUnit);
            var qr256 = SelectedQuantity.Create(Rational256.Parse(InputValue, CultureInfo.InvariantCulture), InputUnit);

            InputFloat = qf.Value;
            InputDouble = qd.Value;
            InputRational32 = qr32.Value;
            InputRational64 = qr64.Value;
            InputRational128 = qr128.Value;
            InputRational256 = qr256.Value;

            OutputFloat = qf.ConvertTo(OutputUnit).Value;
            OutputDouble = qd.ConvertTo(OutputUnit).Value;
            OutputRational32 = qr32.ConvertTo(OutputUnit).Value;
            OutputRational64 = qr64.ConvertTo(OutputUnit).Value;
            OutputRational128 = qr128.ConvertTo(OutputUnit).Value;
            OutputRational256 = qr256.ConvertTo(OutputUnit).Value;

            InputReference = InputValue.Trim();
            OutputReference = OutputRational256;
        }
    }
}
