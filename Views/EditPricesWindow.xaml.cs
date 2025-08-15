using HotelManagement.ViewModels;
using System.Windows;

namespace HotelManagement.Views
{
    public partial class EditPricesWindow : Window
    {
        public EditPricesWindow()
        {
            DataContext = new EditPricesVM();
            InitializeComponent();
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddPrice.Visibility = AddPrice.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
        }
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            PricesListGrid.IsReadOnly = !PricesListGrid.IsReadOnly;
            Save.Visibility = Save.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
        }
    }
}
