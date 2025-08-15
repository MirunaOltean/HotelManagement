

namespace HotelManagement.Models.EntityLayer
{
    public class AdditionalServices : BasePropertyChanged
    {
        private int? serviceID;
        private string name;
        private bool deleted;
        private float price;

        public int? ServiceID
        {
            get => serviceID;
            set
            {
                serviceID = value;
                NotifyPropertyChanged("ServiceID");
            }
        }
        public bool Deleted
        {
            get => deleted;
            set
            {
                deleted = value;
                NotifyPropertyChanged("Deleted");
            }
        }
        public string Name
        {
            get => name;
            set
            {
                name = value;
                NotifyPropertyChanged("Name");
            }
        }
        public float Price
        {
            get => price;
            set
            {
                price = value;
                NotifyPropertyChanged("Price");
            }
        }
    }
}
