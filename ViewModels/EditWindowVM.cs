using HotelManagement.Models.BusinessLogicLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels.Commands;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace HotelManagement.ViewModels
{
    public class EditWindowVM : BasePropertyChanged
    {
        private Person currentPerson;
        private readonly RoomBLL roomBLL;
        private ObservableCollection<Room> roomslist;
        private Room selecteditem;

        public EditWindowVM(Person person)
        {
            CurrentPerson = person;
            selecteditem = new Room();
            roomBLL = new RoomBLL(this);
            RoomsList = roomBLL.GetAllRooms();
        }

        #region Data Members
        public ObservableCollection<Room> RoomsList
        {
            get => roomslist;
            set
            {
                roomslist = value;
                NotifyPropertyChanged("RoomsList");
            }
        }
        public Person CurrentPerson
        {
            get => currentPerson;
            set
            {
                currentPerson = value;
                NotifyPropertyChanged("CurrentPerson");
            }
        }
        public Room SelectedItem
        {
            get => selecteditem;
            set
            {
                selecteditem = value;
                NotifyPropertyChanged("SelectedItem");
            }
        }

        #endregion

        #region Command Members
        private ICommand addCommand;
        public ICommand AddCommand
        {
            get
            {
                if (addCommand == null)
                {
                    addCommand = new RelayCommand(roomBLL.AddRoom);
                }
                return addCommand;
            }
        }

        private ICommand deleteCommand;
        public ICommand DeleteCommand
        {
            get
            {
                if (deleteCommand == null)
                {
                    deleteCommand = new RelayCommand(roomBLL.DeleteRoom);
                }
                return deleteCommand;
            }
        }

        private ICommand deleteImageCommand;
        public ICommand DeleteImageCommand
        {
            get
            {
                if (deleteImageCommand == null)
                {
                    deleteImageCommand = new RelayCommand(roomBLL.DeleteImage);
                }
                return deleteImageCommand;
            }
        }

        private ICommand deleteFeatureCommand;
        public ICommand DeleteFeatureCommand
        {
            get
            {
                if (deleteFeatureCommand == null)
                {
                    deleteFeatureCommand = new RelayCommand(roomBLL.DeleteFeature);
                }
                return deleteFeatureCommand;
            }
        }

        private ICommand addImageCommand;
        public ICommand AddImageCommand
        {
            get
            {
                if (addImageCommand == null)
                {
                    addImageCommand = new RelayCommand(roomBLL.AddImage);
                }
                return addImageCommand;
            }
        }

        private ICommand addFeatureCommand;
        public ICommand AddFeatureCommand
        {
            get
            {
                if (addFeatureCommand == null)
                {
                    addFeatureCommand = new RelayCommand(roomBLL.AddFeature);
                }
                return addFeatureCommand;
            }
        }

        #endregion
    }
}