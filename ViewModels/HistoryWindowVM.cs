using HotelManagement.Models.BusinessLogicLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels.Commands;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace HotelManagement.ViewModels
{
    public class HistoryWindowVM : BasePropertyChanged
    {
        private ObservableCollection<Rezervation> rezervationslist;
        private readonly RezervationBLL rezervationBLL;
        private Rezervation selecteditem;
        private Person currentPerson;
        public HistoryWindowVM(Person person)
        {
            CurrentPerson = person;
            rezervationBLL = new RezervationBLL(this);
            RezervationsList = rezervationBLL.GetAllRezervations(person);
        }

        #region data members
        public ObservableCollection<Rezervation> RezervationsList
        {
            get => rezervationslist;
            set
            {
                rezervationslist = value;
                NotifyPropertyChanged("RezervationsList");
            }
        }
        public Rezervation SelectedItem
        {
            get => selecteditem;
            set
            {
                selecteditem = value;
                NotifyPropertyChanged("SelectedItem");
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

        #region commands
        private ICommand saveCommand;
        public ICommand SaveCommand
        {
            get
            {
                if (saveCommand == null)
                {
                    saveCommand = new RelayCommand(rezervationBLL.SaveRezervationsStatus);
                }
                return saveCommand;
            }
        }
        #endregion

    }
}
