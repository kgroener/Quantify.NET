using CommunityToolkit.Mvvm.ComponentModel;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Numerics;
using System.Text;

namespace UnitConversionExample.Wpf
{
    internal partial class MainWindowViewModel : ObservableObject
    {
        public MainWindowViewModel()
        {
            Quantities = new ObservableCollection<QuantityList.Quantity>(QuantityList.GetQuantities());
        }

        public ObservableCollection<QuantityList.Quantity> Quantities { get; }

        [ObservableProperty]
        private QuantityList.Quantity _selectedQuantity;

        [ObservableProperty]
        private LazyCollectionView<IUnit>? _inputUnits;

        [ObservableProperty]
        private LazyCollectionView<IUnit>? _outputUnits;

        [ObservableProperty]
        private IUnit _selectedInputUnit;

        [ObservableProperty]
        private IUnit _selectedOutputUnit;

        [ObservableProperty]
        private string _inputValue;

        [ObservableProperty]
        private float _inputFloat;
        [ObservableProperty]
        private double _inputDouble;
        [ObservableProperty]
        private Rational16 _inputRational16;
        [ObservableProperty]
        private Rational32 _inputRational32;
        [ObservableProperty]
        private Rational64 _inputRational64;
        [ObservableProperty]
        private Rational128 _inputRational128;
        [ObservableProperty]
        private Rational256 _inputRational256;

        [ObservableProperty]
        private float _outputFloat;
        [ObservableProperty]
        private double _outputDouble;
        [ObservableProperty]
        private Rational16 _outputRational16;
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
            InputUnits = new LazyCollectionView<IUnit>(newValue.EnumerateUnits());
            OutputUnits = new LazyCollectionView<IUnit>(newValue.EnumerateUnits());
        }

        partial void OnSelectedInputUnitChanged(IUnit value)
        {
            CalculateConversion();
        }

        partial void OnSelectedOutputUnitChanged(IUnit value)
        {
            CalculateConversion();
        }

        partial void OnInputValueChanged(string? oldValue, string newValue)
        {
            CalculateConversion();
        }

        private void CalculateConversion()
        {
            if (string.IsNullOrWhiteSpace(InputValue) || !float.TryParse(InputValue, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
                return;

            if (SelectedInputUnit == null || SelectedOutputUnit == null)
                return;

            var qf = SelectedQuantity.Create(float.Parse(InputValue, CultureInfo.InvariantCulture), SelectedInputUnit);
            var qd = SelectedQuantity.Create(double.Parse(InputValue, CultureInfo.InvariantCulture), SelectedInputUnit);
            var qr16 = SelectedQuantity.Create(Rational16.Parse(InputValue, CultureInfo.InvariantCulture), SelectedInputUnit);
            var qr32 = SelectedQuantity.Create(Rational32.Parse(InputValue, CultureInfo.InvariantCulture), SelectedInputUnit);
            var qr64 = SelectedQuantity.Create(Rational64.Parse(InputValue, CultureInfo.InvariantCulture), SelectedInputUnit);
            var qr128 = SelectedQuantity.Create(Rational128.Parse(InputValue, CultureInfo.InvariantCulture), SelectedInputUnit);
            var qr256 = SelectedQuantity.Create(Rational256.Parse(InputValue, CultureInfo.InvariantCulture), SelectedInputUnit);

            InputFloat = qf.Value;
            InputDouble = qd.Value;
            InputRational16 = qr16.Value;
            InputRational32 = qr32.Value;
            InputRational64 = qr64.Value;
            InputRational128 = qr128.Value;
            InputRational256 = qr256.Value;

            OutputFloat = qf.ConvertTo(SelectedOutputUnit).Value;
            OutputDouble = qd.ConvertTo(SelectedOutputUnit).Value;
            OutputRational16 = qr16.ConvertTo(SelectedOutputUnit).Value;
            OutputRational32 = qr32.ConvertTo(SelectedOutputUnit).Value;
            OutputRational64 = qr64.ConvertTo(SelectedOutputUnit).Value;
            OutputRational128 = qr128.ConvertTo(SelectedOutputUnit).Value;
            OutputRational256 = qr256.ConvertTo(SelectedOutputUnit).Value;
        }
    }
}
