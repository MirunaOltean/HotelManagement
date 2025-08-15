using System;

namespace HotelManagement.Models.EntityLayer
{
    public class Offers : BasePropertyChanged
    {
        private int? offerID;
        private int? typeroomID;
        private string typeroom;
        private string name;
        private DateTime startdate;
        private DateTime finishdate;
        private float totalprice;

        public Offers()
        {
            startdate = DateTime.Now;
            finishdate = DateTime.Now.AddDays(1);
        }

        public int? TypeRoomID
        {
            get => typeroomID;
            set
            {
                typeroomID = value;
                NotifyPropertyChanged("TypeRoomID");
            }
        }
        public string Name
        {
            get => name;
            set
            {
                name = value;
                NotifyPropertyChanged("Name");
            }
        }
        public string TypeRoom
        {
            get => typeroom;
            set
            {
                typeroom = value;
                NotifyPropertyChanged("TypeRoom");
            }
        }
        public int? OfferID
        {
            get => offerID;
            set
            {
                offerID = value;
                NotifyPropertyChanged("OfferID");
            }
        }
        public DateTime StartDate
        {
            get => startdate;
            set
            {
                startdate = value;
                NotifyPropertyChanged("StartDate");
            }
        }
        public DateTime FinishDate
        {
            get => finishdate;
            set
            {
                finishdate = value;
                NotifyPropertyChanged("FinishDate");
            }
        }
        public float TotalPrice
        {
            get => totalprice;
            set
            {
                totalprice = value;
                NotifyPropertyChanged("TotalPrice");
            }
        }
    }
}
