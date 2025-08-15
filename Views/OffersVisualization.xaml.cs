using HotelManagement.Models.BusinessLogicLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels;
using System.Windows;

namespace HotelManagement.Views
{
    public partial class OffersVisualization : Window
    {
        private readonly RoomBLL roomBLL;
        private readonly HotelSite hotelSite;
        public OffersVisualization(Person person, RoomBLL roomBLL, HotelSite hotel)
        {
            DataContext = new OffersVisualizationVM(person);
            this.roomBLL = roomBLL;
            hotelSite = hotel;
            InitializeComponent();
        }

        private void Select_Click(object sender, RoutedEventArgs e)
        {
            OffersVisualizationVM vM = DataContext as OffersVisualizationVM;
            RezervationWindow rezervation = new RezervationWindow(vM.CurrentPerson, vM.SelectedItem, roomBLL,hotelSite);
            rezervation.Show();
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            hotelSite.Show();
            Close();
        }
    }
}
