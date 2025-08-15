using System.Collections.Generic;

namespace HotelManagement.Models.EntityLayer
{
    public class Room : BasePropertyChanged
    {
        private int? roomID;
        private int? typeroomID;
        private float price;
        private string description;
        private List<string> pictures;
        private List<Equipment> roomEquipment;

        public Room()
        {
            pictures = new List<string>();
            roomEquipment = new List<Equipment>();
        }

        public int? RoomID
        {
            get => roomID;
            set
            {
                roomID = value;
                NotifyPropertyChanged("RoomID");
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
        public List<string> Pictures
        {
            get => pictures;
            set
            {
                pictures = value;
                NotifyPropertyChanged("Pictures");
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
        public string Description
        {
            get => description;
            set
            {
                description = value;
                NotifyPropertyChanged("Description");
            }
        }
        public List<Equipment> RoomEquipment
        {
            get => roomEquipment;
            set
            {
                roomEquipment = value;
                NotifyPropertyChanged("RoomEquipment");
            }
        }
    }
}
