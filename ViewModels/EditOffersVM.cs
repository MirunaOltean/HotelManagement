using HotelManagement.Models.BusinessLogicLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels.Commands;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace HotelManagement.ViewModels
{
    public class EditOffersVM : BasePropertyChanged
    {
        private Person currentPerson;
        private ObservableCollection<Offers> offerslist;
        private Offers selecteditem;
        private readonly OffersBLL offersBLL;
        private List<string> typesOfRooms;

        public EditOffersVM(Person person)
        {
            CurrentPerson = person;
            selecteditem = new Offers();
            offersBLL = new OffersBLL(this);
            TypesOfRooms = offersBLL.GetAllTypes();
            OffersList = offersBLL.GetAllOffers();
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
        public ObservableCollection<Offers> OffersList
        {
            get => offerslist;
            set
            {
                offerslist = value;
                NotifyPropertyChanged("OffersList");
            }
        }
        public Offers SelectedItem
        {
            get => selecteditem;
            set
            {
                selecteditem = value;
                NotifyPropertyChanged("SelectedItem");
            }
        }
        public List<string> TypesOfRooms
        {
            get => typesOfRooms;
            set
            {
                typesOfRooms = value;
                NotifyPropertyChanged("TypesOfRooms");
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
                    addCommand = new RelayCommand(offersBLL.AddOffer);
                }
                return addCommand;
            }
        }

        private ICommand saveCommand;
        public ICommand SaveCommand
        {
            get
            {
                if (saveCommand == null)
                {
                    saveCommand = new RelayCommand(offersBLL.EditOffers);
                }
                return saveCommand;
            }
        }

        private ICommand deleteCommand;
        public ICommand DeleteCommand
        {
            get
            {
                if (deleteCommand == null)
                {
                    deleteCommand = new RelayCommand(offersBLL.DeleteOffer);
                }
                return deleteCommand;
            }
        }

        #endregion
    }
}
