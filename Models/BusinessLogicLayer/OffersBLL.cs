using HotelManagement.Models.DataAccessLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;

namespace HotelManagement.Models.BusinessLogicLayer
{
    public class OffersBLL
    {
        private readonly EditOffersVM offersVM;
        private readonly OffersDAL offersDAL = new OffersDAL();
        public OffersBLL(EditOffersVM vM)
        {
            offersVM = vM;
        }
        public OffersBLL() { }

        internal ObservableCollection<Offers> GetAllOffers()
        {
            ObservableCollection<Offers> offers = offersDAL.GetAllOffers();

            foreach (Offers item in offers)
            {
                item.TypeRoom = offersDAL.GetType(item.TypeRoomID);
            }
            return offers;
        }
        internal ObservableCollection<Offers> GetActiveOffers()
        {
            ObservableCollection<Offers> offers = offersDAL.GetAllOffers();
            ObservableCollection<Offers> offers2 = new ObservableCollection<Offers>(offers);

            foreach (Offers item in offers2)
            {
                if (offersDAL.GetActiveOffers(item) == 1)
                {
                    item.TypeRoom = offersDAL.GetType(item.TypeRoomID);
                }
                else
                {
                    _ = offers.Remove(item);
                }
            }
            return offers;
        }
        internal List<string> GetAllTypes()
        {
            return offersDAL.GetAllTypes();
        }
        internal void AddOffer(object obj)
        {
            Offers newOffer = obj as Offers;
            if (newOffer.StartDate >= newOffer.FinishDate)
            {
                _ = MessageBox.Show("Check-out date cannot be before the check-in date!", "Error!", MessageBoxButton.OK);
                return;
            }
            if (newOffer.Name == "")
            {
                _ = MessageBox.Show("Offer name cannot be null!", "Error!", MessageBoxButton.OK);
                return;
            }
            if (newOffer.TotalPrice == 0)
            {
                _ = MessageBox.Show("Price cannot be 0!", "Error!", MessageBoxButton.OK);
                return;
            }
            newOffer.TypeRoomID = offersVM.TypesOfRooms.IndexOf(newOffer.TypeRoom) + 1;
            offersDAL.AddOffer(newOffer);
            offersVM.OffersList = GetAllOffers();
        }
        internal void SelectOffer(object obj)
        {
            throw new NotImplementedException();
        }
        internal void EditOffers()
        {
            foreach (Offers item in offersVM.OffersList)
            {
                if (item.StartDate >= item.FinishDate)
                {
                    _ = MessageBox.Show("Check-out date cannot be before the check-in date!", "Error!", MessageBoxButton.OK);
                    return;
                }
                if (item.Name == "")
                {
                    _ = MessageBox.Show("Offer name cannot be null!", "Error!", MessageBoxButton.OK);
                    return;
                }
                if (item.TotalPrice == 0)
                {
                    _ = MessageBox.Show("Price cannot be 0!", "Error!", MessageBoxButton.OK);
                    return;
                }
                if (!offersVM.TypesOfRooms.Contains(item.TypeRoom))
                {
                    _ = MessageBox.Show("Room type is not valid!", "Error!", MessageBoxButton.OK);
                    return;
                }
            }
            foreach (Offers item in offersVM.OffersList)
            {
                item.TypeRoomID = offersVM.TypesOfRooms.IndexOf(item.TypeRoom) + 1;
                OffersDAL.EditOffer(item);
            }
            offersVM.OffersList = GetAllOffers();
        }
        internal void DeleteOffer(object obj)
        {
            Offers selectedOffer = obj as Offers;
            if (obj == null)
            {
                _ = MessageBox.Show("Select one offer!", "Error!", MessageBoxButton.OK);
                return;
            }
            offersDAL.DeleteOffer(selectedOffer);
            offersVM.OffersList = GetAllOffers();
        }
    }
}
