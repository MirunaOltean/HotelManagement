using HotelManagement.Models.BusinessLogicLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels.Commands;
using System.Windows.Input;

namespace HotelManagement.ViewModels
{
    public class AuthorizedUserVM : BasePropertyChanged
    {
        private readonly PersonBLL persBLL = new PersonBLL();
        private Person currentPerson;

        public AuthorizedUserVM()
        {
            currentPerson = new Person();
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


        #region Commands

        private ICommand logCommand;
        public ICommand LogCommand
        {
            get
            {
                if (logCommand == null)
                {
                    logCommand = new RelayCommand(persBLL.CheckPerson);
                }
                return logCommand;
            }
        }

        #endregion
    }
}
