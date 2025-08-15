using HotelManagement.Models.BusinessLogicLayer;
using HotelManagement.Models.EntityLayer;
using System.Collections.ObjectModel;

namespace HotelManagement.ViewModels
{
    public class OffersVisualizationVM : BasePropertyChanged
    {
        private ObservableCollection<Offers> offerslist;
        private readonly OffersBLL offersBLL;
        private Offers selecteditem;
        private Person currentPerson;
        public OffersVisualizationVM(Person person)
        {
            CurrentPerson = person;
            offersBLL = new OffersBLL();
            offerslist = offersBLL.GetActiveOffers();
        }

        #region data members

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

    }
}
