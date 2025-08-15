using HotelManagement.Exceptions;
using HotelManagement.Models.DataAccessLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.Views;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;

namespace HotelManagement.Models.BusinessLogicLayer
{
    public class PersonBLL
    {
        private readonly PersonDAL PersonDAL = new PersonDAL();

        public ObservableCollection<Person> GetAllPersons()
        {
            return PersonDAL.GetAllPersons();
        }
        public void AddPerson(object[] obj)
        {
            Person person = obj[0] as Person;
            if (string.IsNullOrEmpty(person.FirstName) || string.IsNullOrEmpty(person.LastName))
            {
                _ = MessageBox.Show("Name fields can't be empty!", "Fail!", MessageBoxButton.OK);
                return;
            }
            if (string.IsNullOrEmpty(person.Password))
            {
                _ = MessageBox.Show("Password field can't be empty!", "Fail!", MessageBoxButton.OK);
                return;
            }

            person = PersonDAL.AddPerson(person);

            if (person.PersonID != null)
            {
                HotelSite site = new HotelSite(person)
                {
                    Top = 30,
                    Left = 330
                };
                site.Show();
                (obj[1] as NewUserWindow).Close();
            }
        }
        internal List<string> GetPersonTypes()
        {
            return PersonDAL.GetPersonTypes();
        }
        public void CheckPerson(object[] a)
        {
            Person Person = a[0] as Person;
            if (string.IsNullOrEmpty(Person.FirstName) || string.IsNullOrEmpty(Person.LastName))
            {
                _ = MessageBox.Show("Person name needs to be mentioned!", "Login Failed", MessageBoxButton.OK);
                return;
            }
            if (string.IsNullOrEmpty(Person.Password))
            {
                _ = MessageBox.Show("Password field cannot be empty!", "Login Failed", MessageBoxButton.OK);
                return;
            }
            Person = PersonDAL.CheckPerson(Person);
            if (Person.PersonID != null)
            {
                HotelSite site = new HotelSite(Person)
                {
                    Top = 30,
                    Left = 330
                };
                site.Show();
                (a[1] as AuthorizedUser).Close();
            }
            else
            {
                _ = MessageBox.Show("Username or Password are incorrect!", "Login Failed", MessageBoxButton.OK);
            }
        }
        public void ModifyPerson(Person Person)
        {
            if (Person == null)
            {
                throw new HotelException("Trebuie selectata o Person");
            }
            if (string.IsNullOrEmpty(Person.FirstName) || string.IsNullOrEmpty(Person.LastName))
            {
                throw new HotelException("Trebuie precizat numele persoanei");
            }
            PersonDAL.ModifyPerson(Person);
        }
        public void DeletePerson(Person Person)
        {
            if (Person == null)
            {
                throw new HotelException("Trebuie precizata o Person!");
            }
            PersonDAL.DeletePerson(Person);
        }
    }
}
