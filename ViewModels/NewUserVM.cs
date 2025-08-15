using HotelManagement.Models.BusinessLogicLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels.Commands;
using System.Collections.Generic;
using System.Windows.Input;

namespace HotelManagement.ViewModels
{
    public class NewUserVM : BasePropertyChanged
    {
        private readonly PersonBLL persBLL = new PersonBLL();
        private Person currentPerson;
        private List<string> personTypes;

        public NewUserVM()
        {
            CurrentPerson = new Person();
            PersonTypes = persBLL.GetPersonTypes();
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

        public List<string> PersonTypes
        {
            get => personTypes;
            set
            {
                personTypes = value;
                NotifyPropertyChanged("PersonTypes");
            }
        }
        #endregion

        #region commands

        private ICommand createCommand;
        public ICommand CreateCommand
        {
            get
            {
                if (createCommand == null)
                {
                    createCommand = new RelayCommand(persBLL.AddPerson);
                }
                return createCommand;
            }
        }

        #endregion
    }
}
