
namespace HotelManagement.Models.EntityLayer
{
    public class Prices : BasePropertyChanged
    {
        private int? priceID;
        private string month;
        private int? typeroomID;
        private string typeroom;
        private float price;
        private bool deleted;
        public int? PriceID
        {
            get => priceID;
            set
            {
                priceID = value;
                NotifyPropertyChanged("PriceID");
            }
        }
        public string Month
        {
            get => month;
            set
            {
                month = value;
                NotifyPropertyChanged("Month");
            }
        }
        public string TypeRoom
        {
            get => typeroom;
            set
            {
                typeroom = value;
                NotifyPropertyChanged("TypeRoom");
            }
        }
        public int? TypeRoomID
        {
            get => typeroomID;
            set
            {
                typeroomID = value;
                NotifyPropertyChanged("TypeRoomID");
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
        public bool Deleted
        {
            get => deleted;
            set
            {
                deleted = value;
                NotifyPropertyChanged("Deleted");
            }
        }
    }
}
