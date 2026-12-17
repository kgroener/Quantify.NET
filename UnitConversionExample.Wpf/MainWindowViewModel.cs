using CommunityToolkit.Mvvm.ComponentModel;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Text;

namespace UnitConversionExample.Wpf
{
    internal partial class MainWindowViewModel : ObservableObject, INotifyDataErrorInfo
    {
        private static readonly MethodInfo ParseUnitMethod =
            typeof(MainWindowViewModel).GetMethod(nameof(ParseUnit), BindingFlags.NonPublic | BindingFlags.Static)!;

        private readonly Dictionary<string, string> _errors = new();
        private Func<string, IUnit?>? _parseUnit;

        public MainWindowViewModel()
        {
            Quantities = new ObservableCollection<QuantityList.Quantity>(QuantityList.GetQuantities());
            SelectedQuantity = Quantities[0];
            InputValue = "1";
        }

        public ObservableCollection<QuantityList.Quantity> Quantities { get; }

        [ObservableProperty]
        private QuantityList.Quantity _selectedQuantity;

        [ObservableProperty]
        private LazyCollectionView<IUnit>? _inputUnits;

        [ObservableProperty]
        private LazyCollectionView<IUnit>? _outputUnits;

        [ObservableProperty]
        private IUnit? _selectedInputUnit;

        [ObservableProperty]
        private IUnit? _selectedOutputUnit;

        /// <summary>
        /// Free-text unit entered (or selected) in the input unit box, e.g. "km/h" or "meter per second".
        /// </summary>
        [ObservableProperty]
        private string? _inputUnitText;

        /// <summary>
        /// Free-text unit entered (or selected) in the output unit box.
        /// </summary>
        [ObservableProperty]
        private string? _outputUnitText;

        /// <summary>
        /// The unit actually used for the input, either selected from the list or parsed from <see cref="InputUnitText"/>.
        /// </summary>
        [ObservableProperty]
        private IUnit? _inputUnit;

        /// <summary>
        /// The unit actually used for the output, either selected from the list or parsed from <see cref="OutputUnitText"/>.
        /// </summary>
        [ObservableProperty]
        private IUnit? _outputUnit;

        [ObservableProperty]
        private string _inputValue;

        [ObservableProperty]
        private float _inputFloat;
        [ObservableProperty]
        private double _inputDouble;
        [ObservableProperty]
        private Rational32 _inputRational32;
        [ObservableProperty]
        private Rational64 _inputRational64;
        [ObservableProperty]
        private Rational128 _inputRational128;
        [ObservableProperty]
        private Rational256 _inputRational256;

        /// <summary>
        /// The input value text the displayed input values were calculated from; the exact value the input datatypes are compared against.
        /// </summary>
        [ObservableProperty]
        private string? _inputReference;

        /// <summary>
        /// The most precise (Rational256) conversion result; the value the output datatypes are compared against.
        /// </summary>
        [ObservableProperty]
        private Rational256? _outputReference;

        [ObservableProperty]
        private float _outputFloat;
        [ObservableProperty]
        private double _outputDouble;
        [ObservableProperty]
        private Rational32 _outputRational32;
        [ObservableProperty]
        private Rational64 _outputRational64;
        [ObservableProperty]
        private Rational128 _outputRational128;
        [ObservableProperty]
        private Rational256 _outputRational256;

        partial void OnSelectedQuantityChanged(QuantityList.Quantity? oldValue, QuantityList.Quantity newValue)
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

        partial void OnInputValueChanged(string? oldValue, string newValue)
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
            return propertyName is not null && _errors.TryGetValue(propertyName, out var error) ? new[] { error } : Array.Empty<string>();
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
