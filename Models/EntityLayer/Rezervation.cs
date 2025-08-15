using System;

namespace HotelManagement.Models.EntityLayer
{
    public class Rezervation : BasePropertyChanged
    {
        private int? rezervationID;
        private int? statusID;
        private string status;
        private bool deleted;
        private int? personID;
        private DateTime startdate;
        private DateTime finishdate;
        private float totalprice;
        private int? offerID;

        public Rezervation()
        {
            offerID = 0;
            statusID = 1;
            status = "Active";
            RezervationID = -1;
        }

        public int? RezervationID
        {
            get => rezervationID;
            set
            {
                rezervationID = value;
                NotifyPropertyChanged("RezervationID");
            }
        }
        public bool Deleted
        {
            get => deleted;
            set
            {
                deleted = value;
                NotifyPropertyChanged("Deleted");
            }
        }
        public int? PersonID
        {
            get => personID;
            set
            {
                personID = value;
                NotifyPropertyChanged("RezervationID");
            }
        }
        public int? StatusID
        {
            get => statusID;
            set
            {
                statusID = value;
                NotifyPropertyChanged("StatusID");
            }
        }
        public string Status
        {
            get => status;
            set
            {
                status = value;
                NotifyPropertyChanged("Status");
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
