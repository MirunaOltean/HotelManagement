using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels;
using System.Windows;

namespace HotelManagement.Views
{
    public partial class EditOffersWindow : Window
    {
        public EditOffersWindow(Person currentPerson)
        {
            DataContext = new EditOffersVM(currentPerson);
            InitializeComponent();
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddOffer.Visibility = AddOffer.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
        }
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            OffersListGrid.IsReadOnly = !OffersListGrid.IsReadOnly;
            Save.Visibility = Save.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
        }
    }
}
