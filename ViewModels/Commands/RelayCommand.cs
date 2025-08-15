using HotelManagement.Models.EntityLayer;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace HotelManagement.ViewModels.Commands
{
    public class RelayCommand : Base, ICommand
    {
        private readonly Action<object> commandTask;
        private readonly Action<object[]> checkPerson;
        private readonly Action<List<DateTime>> checkDates;
        private readonly Action rezerve;

        public RelayCommand(Action<object> workToDo)
        {
            commandTask = workToDo;
        }

        public RelayCommand(Action<object[]> workToDo)
        {
            checkPerson = workToDo;
        }
        public RelayCommand(Action<List<DateTime>> checkDates1)
        {
            checkDates = checkDates1;
        }

        public RelayCommand(Action rezerve)
        {
            this.rezerve = rezerve;
        }

        private static bool DefaultCanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            commandTask?.Invoke(parameter);
            checkPerson?.Invoke(parameter as object[]);
            checkDates?.Invoke(parameter as List<DateTime>);
            rezerve?.Invoke();
        }
    }
}

