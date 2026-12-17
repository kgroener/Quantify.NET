using System.Windows;
using System.Windows.Controls;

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