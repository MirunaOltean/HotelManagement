using HotelManagement.Models.BusinessLogicLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace HotelManagement.Views
{
    public partial class RezervationWindow : Window
    {
        private readonly HotelSite hotel;
        public RezervationWindow(Person currentPerson, DateTime startdate, DateTime enddate, RoomBLL roomBLL,HotelSite hotelSite)
        {
            DataContext = new RezervationVM(roomBLL, startdate, enddate);
            hotel = hotelSite;
            InitializeComponent();
            (DataContext as RezervationVM).CurrentPerson = currentPerson;
        }
        public RezervationWindow(Person currentPerson, Offers selectedOffer, RoomBLL roomBLL,HotelSite hotelSite)
        {
            DataContext = new RezervationVM(roomBLL, selectedOffer.StartDate, selectedOffer.FinishDate);
            InitializeComponent();
            hotel = hotelSite;
            (DataContext as RezervationVM).CurrentPerson = currentPerson;
            (DataContext as RezervationVM).CurrentRezervation.OfferID = selectedOffer.OfferID;
            (DataContext as RezervationVM).SelectedRooms[selectedOffer.TypeRoomID.Value - 1] = 1;
            (DataContext as RezervationVM).CurrentRezervation.TotalPrice = selectedOffer.TotalPrice;
            (DataContext as RezervationVM).GetPricesBLL().SetPrice(selectedOffer.TotalPrice);

            rooms.Visibility = Visibility.Collapsed;
            OfferRoom.Visibility = Visibility.Visible;
            Offertype.Visibility = Visibility.Visible;
            OfferRoom.Content = selectedOffer.TypeRoom;
        }
        private void CheckBox_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            bool check = !(sender as CheckBox).IsChecked.Value;
            string name = (sender as CheckBox).Content.ToString();
            if (check && !(DataContext as RezervationVM).ServicesSelected.Contains(name))
            {
                (DataContext as RezervationVM).ServicesSelected.Add((sender as CheckBox).Content.ToString());
            }
            else if (check == false && (DataContext as RezervationVM).ServicesSelected.Contains(name))
            {
                _ = (DataContext as RezervationVM).ServicesSelected.Remove((sender as CheckBox).Content.ToString());
            }
            (DataContext as RezervationVM).CurrentRezervation.TotalPrice = (DataContext as RezervationVM).GetPricesBLL().UpdateServices(
                (DataContext as RezervationVM).ServicesSelected,
                (DataContext as RezervationVM).AdditionalServices);
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            FinishRezervation fr = new FinishRezervation(
                (DataContext as RezervationVM).CurrentRezervation,
                (DataContext as RezervationVM).SelectedRooms,
                (DataContext as RezervationVM).ServicesSelected,
                (DataContext as RezervationVM).CurrentPerson,
                this);
            fr.Show();
            Hide();
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            hotel.Show();
            Close();
        }
    }
}
