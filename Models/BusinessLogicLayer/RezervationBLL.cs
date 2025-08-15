using HotelManagement.Models.DataAccessLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels;
using System.Collections.ObjectModel;
using System.Windows;

namespace HotelManagement.Models.BusinessLogicLayer
{
    public class RezervationBLL
    {
        private readonly RezervationDAL rezervationDAL = new RezervationDAL();
        private readonly FinishRezervationVM siteVM;
        private readonly HistoryWindowVM historyVM;

        public RezervationBLL(FinishRezervationVM vM)
        {
            siteVM = vM;
        }
        public RezervationBLL(HistoryWindowVM windowVM)
        {
            historyVM = windowVM;
        }


        public ObservableCollection<Rezervation> GetAllRezervations(Person person)
        {
            ObservableCollection<Rezervation> rezervations = new ObservableCollection<Rezervation>(rezervationDAL.GetAllRezervations(person));
            return rezervations;
        }
        public void Rezerve()
        {
            siteVM.CurrentRezervation.RezervationID = rezervationDAL.Rezerve(siteVM.CurrentPerson, siteVM.CurrentRezervation);

            if (siteVM.CurrentRezervation.RezervationID == -1)
            {
                _ = MessageBox.Show("Rezervation failed", "Error", MessageBoxButton.OK);
            }
            else
            {
                rezervationDAL.ServicesRezerve(siteVM.CurrentRezervation.RezervationID, siteVM.ServicesSelected);
                rezervationDAL.RoomsRezerve(siteVM.CurrentRezervation, siteVM.SelectedRooms);
                _ = MessageBox.Show("Rezervation complete", "Done", MessageBoxButton.OK);
            }
        }
        internal void SaveRezervationsStatus(object obj)
        {
            foreach (Rezervation item in (obj as ObservableCollection<Rezervation>))
            {
                if (rezervationDAL.GetStatus(item.StatusID) == "Canceled" && item.Status != "Canceled")
                {
                    _ = MessageBox.Show("Cannot change the status of a canceled rezervation!", "Error", MessageBoxButton.OK);
                    historyVM.RezervationsList = rezervationDAL.GetAllRezervations(historyVM.CurrentPerson);
                    return;
                }
                if (rezervationDAL.GetStatus(item.StatusID) == "Paid" && (item.Status == "Canceled" || item.Status == "Active"))
                {
                    _ = MessageBox.Show("Can't change the status of a rezervation that's been already paid!", "Error", MessageBoxButton.OK);
                    historyVM.RezervationsList = rezervationDAL.GetAllRezervations(historyVM.CurrentPerson);
                    return;
                }
                if (item.Status != "Active" && item.Status != "Canceled" && item.Status != "Paid")
                {
                    _ = MessageBox.Show("Status is not valid!\n Valid Options are : Active, Canceled, Paid", "Error", MessageBoxButton.OK);
                    historyVM.RezervationsList = rezervationDAL.GetAllRezervations(historyVM.CurrentPerson);
                    return;
                }
            }
            foreach (Rezervation item in (obj as ObservableCollection<Rezervation>))
            {
                rezervationDAL.SaveRezervationStatus(item);
            }
            _ = MessageBox.Show("Changes Saved", "Success!", MessageBoxButton.OK);
        }
    }
}