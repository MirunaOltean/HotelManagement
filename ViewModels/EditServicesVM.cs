using HotelManagement.Models.BusinessLogicLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels.Commands;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace HotelManagement.ViewModels
{
    public class EditServicesVM : BasePropertyChanged
    {
        private readonly ServiceBLL serviceBLL;
        private ObservableCollection<AdditionalServices> servicesList;
        private AdditionalServices selectedItem;
        public EditServicesVM()
        {
            serviceBLL = new ServiceBLL(this);
            selectedItem = new AdditionalServices();
            ServicesList = serviceBLL.GetAllServices();
        }

        #region Data Members
        public ObservableCollection<AdditionalServices> ServicesList
        {
            get => servicesList;
            set
            {
                servicesList = value;
                NotifyPropertyChanged("ServicesList");
            }
        }
        public AdditionalServices SelectedItem
        {
            get => selectedItem;
            set
            {
                selectedItem = value;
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
                    addCommand = new RelayCommand(serviceBLL.AddService);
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
                    saveCommand = new RelayCommand(serviceBLL.EditServices);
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
                    deleteCommand = new RelayCommand(serviceBLL.DeleteService);
                }
                return deleteCommand;
            }
        }

        #endregion
    }
}
