using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels;
using System.Collections.Generic;
using System.Windows;

namespace HotelManagement.Views
{
    public partial class FinishRezervation : Window
    {
        private readonly RezervationWindow window;

        public FinishRezervation(Rezervation currentRezervation, List<int> selectedRooms, List<string> servicesSelected, Person p, RezervationWindow rezervation)
        {
            DataContext = new FinishRezervationVM(currentRezervation, selectedRooms, servicesSelected, p);
            window = rezervation;
            InitializeComponent();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            window.Show();
            Close();
        }
    }
}
