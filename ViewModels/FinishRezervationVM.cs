using HotelManagement.Models.BusinessLogicLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels.Commands;
using System.Collections.Generic;
using System.Windows.Input;

namespace HotelManagement.ViewModels
{
    public class FinishRezervationVM : BasePropertyChanged
    {
        private Person currentPerson;
        private List<int> selectedRooms;
        private List<string> servicesSelected;
        private Rezervation rezervation;
        private readonly RezervationBLL rezervationBLL;

        public FinishRezervationVM(Rezervation currentRezervation, List<int> selectedRooms, List<string> servicesSelected, Person p)
        {
            CurrentRezervation = currentRezervation;
            SelectedRooms = selectedRooms;
            ServicesSelected = servicesSelected;
            CurrentPerson = p;
            rezervationBLL = new RezervationBLL(this);
        }

        #region Data Members
        public List<int> SelectedRooms
        {
            get => selectedRooms;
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

        #endregion

        #region Commands

        private ICommand rezerveCommand;
        public ICommand RezerveCommand
        {
            get
            {
                if (rezerveCommand == null)
                {
                    rezerveCommand = new RelayCommand(rezervationBLL.Rezerve);
                }
                return rezerveCommand;
            }
        }

        #endregion
    }
}
