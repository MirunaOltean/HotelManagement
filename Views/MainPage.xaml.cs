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
    public partial class MainPage : Window
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Authorized_User_Click(object sender, RoutedEventArgs e)
        {
            AuthorizedUser user = new AuthorizedUser();
            user.Show();
            Close();
        }

        private void Unauthorized_User_Click(object sender, RoutedEventArgs e)
        {
            HotelSite user = new HotelSite(null)
            {
                Top = 30,
                Left = 330
            };
            user.Show();
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
