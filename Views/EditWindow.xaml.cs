using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace HotelManagement.Views
{
    public partial class EditWindow : Window
    {
        public EditWindow(Person person)
        {
            DataContext = new EditWindowVM(person);
            InitializeComponent();
        }
        private void PlusFeature_Click(object sender, RoutedEventArgs e)
        {
            if ((DataContext as EditWindowVM).SelectedItem.RoomID != null)
            {
                AddButton.Visibility = Visibility.Visible;
                featureText.Visibility = Visibility.Visible;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            LabelDescription.Visibility = Visibility.Visible;
            txtdescription.Visibility = Visibility.Visible;
            Add.Visibility = Visibility.Visible;
        }
    }
}
