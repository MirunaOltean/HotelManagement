
namespace HotelManagement.Models.EntityLayer
{
    public class Person : BasePropertyChanged
    {
        private int? personID;
        private string firstname;
        private string lastname;
        private string password;
        private int? typeID;
        private string type;

        public int? PersonID
        {
            get => personID;
            set
            {
                personID = value;
                NotifyPropertyChanged("PersonID");
            }
        }
        public string FirstName
        {
            get => firstname;
            set
            {
                firstname = value;
                NotifyPropertyChanged("FirstName");
            }
        }
        public string LastName
        {
            get => lastname;
            set
            {
                lastname = value;
                NotifyPropertyChanged("LastName");
            }
        }
        public string Password
        {
            get => password;
            set
            {
                password = value;
                NotifyPropertyChanged("Password");
            }
        }
        public int? TypeID
        {
            get => typeID;
            set
            {
                typeID = value;
                NotifyPropertyChanged("TypeID");
            }
        }
        public string Type
        {
            get => type;
            set
            {
                type = value;
                NotifyPropertyChanged("Type");
            }
        }

    }
}
