using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels;
using System.Windows;

namespace HotelManagement.Views
{
    public partial class HotelSite : Window
    {
        public HotelSite(Person Person)
        {
            InitializeComponent();

            if (Person != null)
                (DataContext as HotelSiteVM).CurrentPerson = Person;
            else (DataContext as HotelSiteVM).CurrentPerson.PersonID = -1;

        }

        private void Rezerve_Click(object sender, RoutedEventArgs e)
        {
            if (StartDate.SelectedDate == null || EndDate.SelectedDate == null || Rezerve.Tag.ToString() == "0")
            {
                _ = MessageBox.Show("Choose a time interval", "Error!!", MessageBoxButton.OK);
                return;
            }
            RezervationWindow rezervation = new RezervationWindow((DataContext as HotelSiteVM).CurrentPerson,
                StartDate.SelectedDate.Value, EndDate.SelectedDate.Value, (DataContext as HotelSiteVM).GetRoomBLL(),this);
            rezervation.Show();
        }
        private void Rooms_Click(object sender, RoutedEventArgs e)
        {
            EditWindow edit = new EditWindow((DataContext as HotelSiteVM).CurrentPerson);
            edit.Show();
        }
        private void Services_Click(object sender, RoutedEventArgs e)
        {
            EditServicesWindow editServices = new EditServicesWindow();
            editServices.Show();
        }
        private void Offers_Click(object sender, RoutedEventArgs e)
        {
            EditOffersWindow editOffers = new EditOffersWindow((DataContext as HotelSiteVM).CurrentPerson);
            editOffers.Show();
        }
        private void Prices_Click(object sender, RoutedEventArgs e)
        {
            EditPricesWindow edit = new EditPricesWindow();
            edit.Show();
        }
        private void SeeOffers_Click(object sender, RoutedEventArgs e)
        {
            OffersVisualization offers = new OffersVisualization((DataContext as HotelSiteVM).CurrentPerson, (DataContext as HotelSiteVM).GetRoomBLL(),this);
            offers.Show();
            Hide();
        }
        private void History_Click(object sender, RoutedEventArgs e)
        {
            HistoryWindow history = new HistoryWindow((DataContext as HotelSiteVM).CurrentPerson);
            history.Show();
        }
    }
}
