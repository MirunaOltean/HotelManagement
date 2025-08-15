using HotelManagement.Models.BusinessLogicLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels.Commands;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace HotelManagement.ViewModels
{
    public class HotelSiteVM : BasePropertyChanged
    {
        private Person currentPerson;
        private readonly RoomBLL roomBLL;
        private ObservableCollection<Room> hotelRooms;
        private ObservableCollection<Rezervation> rezervations;
        private Visibility dateschosen;
        public HotelSiteVM()
        {
            currentPerson = new Person();
            roomBLL = new RoomBLL(this);
            HotelRooms = new ObservableCollection<Room>(roomBLL.GetAllRooms());
            DatesChosen = Visibility.Hidden;


            //HotelRooms = new ObservableCollection<Room>();
            //HotelRooms.Add(new Room()
            //{
            //    RoomID = 1,
            //    TypeRoomID = 1,
            //    Free = true,
            //    Pictures = new List<string>() {
            //    "/HotelManagement;Component/Pictures/HotelRooms/Room 1/Img1.jpg",
            //     "/HotelManagement;Component/Pictures/HotelRooms/Room 1/Img2.jpg"
            //},
            //    Price = 300,
            //    Description = "Double Room",
            //    RoomEquipment = new List<Equipment>() { new Equipment() { Name = "bed" }, new Equipment() { Name = "closet" } }
            //});
            //HotelRooms.Add(new Room()
            //{
            //    RoomID = 2,
            //    TypeRoomID = 2,
            //    Free = true,
            //    Price = 200,
            //    Description = "Single Room",
            //    RoomEquipment = new List<Equipment>() {
            //        new Equipment() { Name = "bed" },
            //           new Equipment() { Name = "bkkkkkkkkkkkkkkked" },
            //           new Equipment() { Name = "bkkkkkkkkkkkkkkked" },
            //           new Equipment() { Name = "bkkkkkkkkkkkkkkked" },
            //           new Equipment() { Name = "bkkkkkkkkkkkkkkked" },
            //        new Equipment() { Name = "closet" } }
            //});

        }

        #region Data Members
        public Person CurrentPerson
        {
            get => currentPerson;
            set
            {
                currentPerson = value;
                NotifyPropertyChanged("CurrentPerson");
            }
        }
        public RoomBLL GetRoomBLL()
        {
            return roomBLL;
        }
        public ObservableCollection<Room> HotelRooms
        {
            get => hotelRooms;
            set
            {
                hotelRooms = value;
                NotifyPropertyChanged("HotelRooms");
            }
        }
        public ObservableCollection<Rezervation> Rezervations
        {
            get => rezervations;
            set
            {
                rezervations = value;
                NotifyPropertyChanged("Persons");
            }
        }
        public Visibility DatesChosen
        {
            get => dateschosen;
            set
            {
                dateschosen = value;
                NotifyPropertyChanged("DatesChosen");
            }
        }
        #endregion

        #region Commands
        private ICommand checkdatesCommand;
        public ICommand CheckDatesCommand
        {
            get
            {
                if (checkdatesCommand == null)
                {
                    checkdatesCommand = new RelayCommand(roomBLL.CheckDates);
                }
                return checkdatesCommand;
            }
        }

        #endregion

    }
}
