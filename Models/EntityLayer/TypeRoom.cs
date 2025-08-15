namespace HotelManagement.Models.EntityLayer
{
    public class TypeRoom : BasePropertyChanged
    {
        private int? typeroomID;
        private float price;
        private bool deleted;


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
