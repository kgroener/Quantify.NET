using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UnitConversionExample.Wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }

        private void OnUnitScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            //if (sender is ComboBox { ItemsSource: LazyCollectionView<IUnit> view } &&
            //    e.ExtentHeight > 0 &&
            //    e.VerticalOffset + e.ViewportHeight >= e.ExtentHeight - Math.Max(1, e.ViewportHeight * 0.2))
            //{
            //    view.RequestMoreItems();
            //}
        }
    }
}