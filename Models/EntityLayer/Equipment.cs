
namespace HotelManagement.Models.EntityLayer
{
    public class Equipment : BasePropertyChanged
    {
        private int? equipmentID;
        private string name;
        private bool deleted;

        public int? EquipmentID
        {
            get => equipmentID;
            set
            {
                equipmentID = value;
                NotifyPropertyChanged("EquipmentID");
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
    }
}
