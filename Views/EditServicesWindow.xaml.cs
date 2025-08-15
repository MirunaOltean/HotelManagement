using HotelManagement.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HotelManagement.Views
{
    public partial class EditServicesWindow : Window
    {
        public EditServicesWindow()
        {
            DataContext = new EditServicesVM();
            InitializeComponent();
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddOffer.Visibility = AddOffer.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
        }
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            ServicesListGrid.IsReadOnly = !ServicesListGrid.IsReadOnly;
            Save.Visibility = Save.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
        }
    }
}
