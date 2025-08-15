using HotelManagement.Models.DataAccessLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;

namespace HotelManagement.Models.BusinessLogicLayer
{
    public class PricesBLL
    {
        private readonly PricesDAL pricesDAL = new PricesDAL();
        private readonly List<Prices> prices;
        private float RoomsPrice;
        private float ServicePrice;
        private readonly EditPricesVM editPricesVM;

        public PricesBLL()
        {
            prices = GetAllPrices();
            RoomsPrice = 0.0f;
            ServicePrice = 0.0f;
        }
        public PricesBLL(EditPricesVM vM)
        {
            editPricesVM = vM;
        }

        public List<Prices> GetAllPrices()
        {
            List<Prices> prices = new List<Prices>(pricesDAL.GetAllPrices());
            if (editPricesVM != null)
            {
                if (editPricesVM.TypesOfRooms != null)
                {
                    foreach (Prices item in prices)
                    {
                        item.TypeRoom = editPricesVM.TypesOfRooms.ElementAt(item.TypeRoomID.Value - 1);
                    }
                }
            }
            return prices;
        }
        internal float UpdatePrice(DateTime startDate, DateTime endDate, List<int> selectedRooms)
        {
            int days = (int)(endDate - startDate).TotalDays;
            float totalPrice = 0.0f;

            if (endDate.Month == startDate.Month)
            {
                string month = startDate.ToString("MMMM");
                for (int i = 0; i < selectedRooms.Count; i++)
                {
                    for (int j = 0; j < prices.Count; j++)
                    {
                        if (prices[j].Month == month && prices[j].TypeRoomID == i + 1)
                        {
                            totalPrice += prices[j].Price * selectedRooms[i];
                            break;
                        }
                    }
                }
                RoomsPrice = totalPrice * days;
                return RoomsPrice + ServicePrice;
            }
            else
            {
                int daysFirstMonth = (int)(new DateTime(endDate.Year, endDate.Month, 1) - startDate).TotalDays;
                int daysSecondMonth = (int)(endDate - new DateTime(endDate.Year, endDate.Month, 1)).TotalDays;
                string month = startDate.ToString("MMMM");
                string month2 = endDate.ToString("MMMM");

                for (int j = 0; j < prices.Count; j++)
                {
                    if (prices[j].Month == month)
                    {
                        totalPrice += prices[j].Price * daysFirstMonth;
                    }
                    else if (prices[j].Month == month2)
                    {
                        totalPrice += prices[j].Price * daysSecondMonth;
                    }
                }
                return totalPrice;
            }
        }
        internal void DeletePrice(object obj)
        {
            Prices selectedPrice = obj as Prices;
            if (obj == null)
            {
                _ = MessageBox.Show("Select one item!", "Error!", MessageBoxButton.OK);
                return;
            }
            pricesDAL.DeletePrice(selectedPrice);
            editPricesVM.PricesList = GetAllPrices();
        }
        internal void EditPrices()
        {
            foreach (Prices item in editPricesVM.PricesList)
            {
                bool result = DateTime.TryParseExact(item.Month, "MMMM", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
                if (item.Month == "")
                {
                    _ = MessageBox.Show("Month field cannot be null!", "Error!", MessageBoxButton.OK);
                    return;
                }
                if (result == false)
                {
                    _ = MessageBox.Show("Month field is not valid!", "Error!", MessageBoxButton.OK);
                    return;
                }
                if (item.Price == 0)
                {
                    _ = MessageBox.Show("Price cannot be 0!", "Error!", MessageBoxButton.OK);
                    return;
                }
                if (!editPricesVM.TypesOfRooms.Contains(item.TypeRoom))
                {
                    _ = MessageBox.Show("Room type is not valid!", "Error!", MessageBoxButton.OK);
                    return;
                }
            }
            foreach (Prices item in editPricesVM.PricesList)
            {
                item.TypeRoomID = editPricesVM.TypesOfRooms.IndexOf(item.TypeRoom) + 1;
                pricesDAL.EditPrice(item);
            }
            editPricesVM.PricesList = GetAllPrices();
        }
        internal void AddNewPrice(object obj)
        {
            Prices newPrice = obj as Prices;
            bool result = DateTime.TryParseExact(newPrice.Month, "MMMM", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
            if (newPrice.Month == "")
            {
                _ = MessageBox.Show("Month cannot be null!", "Error!", MessageBoxButton.OK);
                return;
            }
            if (result == false)
            {
                _ = MessageBox.Show("Month field is not valid!", "Error!", MessageBoxButton.OK);
                return;
            }
            if (newPrice.Price == 0)
            {
                _ = MessageBox.Show("Price cannot be 0!", "Error!", MessageBoxButton.OK);
                return;
            }
            newPrice.TypeRoomID = editPricesVM.TypesOfRooms.IndexOf(newPrice.TypeRoom) + 1;
            pricesDAL.AddPrice(newPrice);
            editPricesVM.PricesList = GetAllPrices();
        }
        internal float UpdateServices(List<string> servicesSelected, ObservableCollection<AdditionalServices> AdditionalServices)
        {
            float totalPrice = RoomsPrice;
            ServicePrice = 0.0f;
            foreach (AdditionalServices item in AdditionalServices)
            {
                if (servicesSelected.Contains(item.Name))
                {
                    totalPrice += item.Price;
                    ServicePrice += item.Price;
                }
            }
            return totalPrice;
        }
        internal void SetPrice(float price)
        {
            RoomsPrice = price;
        }

    }
}
