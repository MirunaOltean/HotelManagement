using HotelManagement.Models.BusinessLogicLayer;
using HotelManagement.Models.EntityLayer;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace HotelManagement.ViewModels
{
    public class RezervationVM : BasePropertyChanged
    {
        private Person currentPerson;
        private readonly RoomBLL roomBLL;
        private readonly ServiceBLL serviceBLL;
        private readonly PricesBLL pricesBLL = new PricesBLL();
        private List<int> selectedRooms;
        private ObservableCollection<AdditionalServices> additionalServices;
        private List<string> servicesSelected;
        private List<Tuple<string, int[]>> freeRooms;
        private Rezervation rezervation;
        public RezervationVM(RoomBLL roombll, DateTime startdate, DateTime enddate)
        {
            roomBLL = roombll;
            ServicesSelected = new List<string>();

            rezervation = new Rezervation();
            CurrentRezervation.StartDate = startdate;
            CurrentRezervation.FinishDate = enddate;

            SelectedRooms = roomBLL.DefaultSelection();
            FreeRooms = roomBLL.GetRoomsByType(CurrentRezervation.StartDate, CurrentRezervation.FinishDate);
            serviceBLL = new ServiceBLL();
            AdditionalServices = serviceBLL.GetAllServices();

        }

        #region Data Members
        public ObservableCollection<AdditionalServices> AdditionalServices
        {
            get => additionalServices;
            set
            {
                additionalServices = value;
                NotifyPropertyChanged("AdditionalServices");
            }
        }
        public List<Tuple<string, int[]>> FreeRooms
        {
            get => freeRooms;
            set
            {
                freeRooms = value;
                NotifyPropertyChanged("FreeRooms");
            }
        }
        public List<int> SelectedRooms
        {
            get
            {
                if (CurrentRezervation.OfferID == 0)
                {
                    CurrentRezervation.TotalPrice = pricesBLL.UpdatePrice(CurrentRezervation.StartDate, CurrentRezervation.FinishDate, selectedRooms);
                }
                return selectedRooms;
            }
            set
            {
                selectedRooms = value;
                NotifyPropertyChanged("SelectedRooms");
            }
        }
        public Rezervation CurrentRezervation
        {
            get => rezervation;
            set
            {
                rezervation = value;
                NotifyPropertyChanged("CurrentRezervation");
            }
        }
        public List<string> ServicesSelected
        {
            get => servicesSelected;
            set
            {
                servicesSelected = value;
                NotifyPropertyChanged("ServicesSelected");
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
        public PricesBLL GetPricesBLL()
        {
            return pricesBLL;
        }

        #endregion
    }
}
