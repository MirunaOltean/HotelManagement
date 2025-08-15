using HotelManagement.Models.DataAccessLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels;
using System.Collections.ObjectModel;
using System.Windows;

namespace HotelManagement.Models.BusinessLogicLayer
{
    public class ServiceBLL
    {
        private readonly ServiceDAL serviceDAL = new ServiceDAL();
        private readonly EditServicesVM editsiteVM;

        public ServiceBLL() { }
        public ServiceBLL(EditServicesVM siteVM)
        {
            editsiteVM = siteVM;
        }


        public ObservableCollection<AdditionalServices> GetAllServices()
        {
            return serviceDAL.GetAllServices();
        }
        internal void AddService(object obj)
        {
            AdditionalServices newService = obj as AdditionalServices;
            if (newService.Name == "")
            {
                _ = MessageBox.Show("Service name cannot be null!", "Error!", MessageBoxButton.OK);
                return;
            }
            if (newService.Price == 0)
            {
                _ = MessageBox.Show("Price cannot be 0!", "Error!", MessageBoxButton.OK);
                return;
            }
            serviceDAL.AddService(newService);
            editsiteVM.ServicesList = GetAllServices();
        }
        internal void EditServices()
        {
            foreach (AdditionalServices item in editsiteVM.ServicesList)
            {
                if (item.Name == "")
                {
                    _ = MessageBox.Show("Service name cannot be null!", "Error!", MessageBoxButton.OK);
                    return;
                }
                if (item.Price == 0)
                {
                    _ = MessageBox.Show("Price cannot be 0!", "Error!", MessageBoxButton.OK);
                    return;
                }
            }
            foreach (AdditionalServices item in editsiteVM.ServicesList)
            {
                serviceDAL.EditService(item);
            }
            editsiteVM.ServicesList = GetAllServices();
        }
        internal void DeleteService(object obj)
        {
            AdditionalServices selectedService = obj as AdditionalServices;
            if (obj == null)
            {
                _ = MessageBox.Show("Select one service!", "Error!", MessageBoxButton.OK);
                return;
            }
            serviceDAL.DeleteService(selectedService);
            editsiteVM.ServicesList = GetAllServices();
        }
    }
}
