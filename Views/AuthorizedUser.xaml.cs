using HotelManagement.ViewModels;
using System.Windows;

namespace HotelManagement.Views
{
    public partial class AuthorizedUser : Window
    {
        public AuthorizedUser()
        {
            InitializeComponent();
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            MainPage page = new MainPage();
            page.Show();
            Close();
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            NewUserWindow newUser = new NewUserWindow();
            newUser.Show();
            Close();
        }

        private void Pass_PasswordChanged(object sender, RoutedEventArgs e)
        {
            (DataContext as AuthorizedUserVM).CurrentPerson.Password = Pass.Password;
        }
    }
}
