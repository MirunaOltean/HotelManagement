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
    public partial class NewUserWindow : Window
    {
        public NewUserWindow()
        {
            DataContext = new NewUserVM();
            InitializeComponent();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            AuthorizedUser page = new AuthorizedUser();
            page.Show();
            Close();
        }

        private void Pass_PasswordChanged(object sender, RoutedEventArgs e)
        {
            (DataContext as NewUserVM).CurrentPerson.Password = Pass.Password;
        }
    }
}
