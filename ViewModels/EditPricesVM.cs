using HotelManagement.Models.BusinessLogicLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels.Commands;
using System.Collections.Generic;
using System.Windows.Input;

namespace HotelManagement.ViewModels
{
    public class EditPricesVM : BasePropertyChanged
    {
        private readonly PricesBLL pricesBLL;
        private readonly OffersBLL offersBLL = new OffersBLL();
        private List<Prices> pricesList;
        private Prices selectedItem;
        private List<string> typesOfRooms;

        public EditPricesVM()
        {
            pricesBLL = new PricesBLL(this);
            selectedItem = new Prices();
            typesOfRooms = offersBLL.GetAllTypes();
            PricesList = pricesBLL.GetAllPrices();
        }

        #region Data Members
        public List<Prices> PricesList
        {
            get => pricesList;
            set
            {
                pricesList = value;
                NotifyPropertyChanged("PricesList");
            }
        }
        public Prices SelectedItem
        {
            get => selectedItem;
            set
            {
                selectedItem = value;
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
                    addCommand = new RelayCommand(pricesBLL.AddNewPrice);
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
                    saveCommand = new RelayCommand(pricesBLL.EditPrices);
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
                    deleteCommand = new RelayCommand(pricesBLL.DeletePrice);
                }
                return deleteCommand;
            }
        }

        #endregion
    }
}
