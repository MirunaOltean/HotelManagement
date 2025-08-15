using HotelManagement.Models.DataAccessLayer;
using HotelManagement.Models.EntityLayer;
using HotelManagement.ViewModels;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace HotelManagement.Models.BusinessLogicLayer
{
    public class RoomBLL
    {
        private readonly RoomDAL roomDAL = new RoomDAL();
        private readonly HotelSiteVM siteVM;
        private readonly EditWindowVM editWindow;

        public RoomBLL(HotelSiteVM siteVM)
        {
            this.siteVM = siteVM;
        }
        public RoomBLL(EditWindowVM e)
        {
            editWindow = e;
        }


        public ObservableCollection<Room> GetAllRooms()
        {
            ObservableCollection<Room> rooms = new ObservableCollection<Room>(roomDAL.GetAllRooms());

            for (int i = 0; i < rooms.Count; i++)
            {
                rooms[i].Pictures = roomDAL.GetAllPicturesForARoom(rooms[i].RoomID);
                rooms[i] = roomDAL.GetTypeRoom(rooms[i]);
                rooms[i] = roomDAL.GetEquipmentForRoom(rooms[i]);
            }

            return rooms;
        }
        internal List<int> DefaultSelection()
        {
            return new List<int>() { 0, 0, 0 };
        }
        public void CheckDates(object[] dates)
        {
            if (dates[0].ToString() == "" || dates[1].ToString() == "")
            {
                _ = MessageBox.Show("Dates need to be valid!", "Search Failed", MessageBoxButton.OK);
                return;
            }
            List<DateTime> date = new List<DateTime>
            {
                DateTime.Parse(dates[0].ToString()),
                DateTime.Parse(dates[1].ToString())
            };
            if (date[0].CompareTo(date[1]) >= 0)
            {
                _ = MessageBox.Show("Check-out date needs to be after the Check-in date!", "Search Failed", MessageBoxButton.OK);
                return;
            }
            if (date[0] <= DateTime.Now)
            {
                _ = MessageBox.Show("Check-in date cannot be earlier than today!", "Search Failed", MessageBoxButton.OK);
                return;
            }

            ObservableCollection<Room> rooms = new ObservableCollection<Room>(roomDAL.GetFreeRooms(date));

            for (int i = 0; i < rooms.Count; i++)
            {
                rooms[i].Pictures = roomDAL.GetAllPicturesForARoom(rooms[i].RoomID);
                rooms[i] = roomDAL.GetTypeRoom(rooms[i]);
                rooms[i] = roomDAL.GetEquipmentForRoom(rooms[i]);
                rooms[i].Price = rooms[i].Price * (float)(date[1] - date[0]).TotalDays;
            }
            siteVM.HotelRooms = new ObservableCollection<Room>(rooms);
            siteVM.DatesChosen = Visibility.Visible;
            (dates[2] as Button).Tag = "1";
        }
        public List<Tuple<string, int[]>> GetRoomsByType(DateTime start, DateTime end)
        {
            List<Tuple<string, int[]>> rooms = new List<Tuple<string, int[]>>(roomDAL.GetRoomsByType(start, end));
            return rooms;
        }
        internal void AddRoom(object obj)
        {
            string description = obj.ToString();
            string[] types = new string[] { "Single Room", "Double Room", "Apartment" };

            if (string.IsNullOrEmpty(description) || description == "System.Windows.Controls.TextBox")
            {
                _ = MessageBox.Show("Room description needs to be mentioned!", "Fail!", MessageBoxButton.OK);
                return;
            }
            if (description.Contains("System.Windows.Controls.TextBox: "))
            {
                description = description.Split(':').Last();
                description = description.Remove(0, 1);
            }

            Room newRoom = new Room()
            {
                Description = description,
                TypeRoomID = Array.FindIndex(types, item => item == description) + 1,
            };
            newRoom = roomDAL.GetEquipmentForRoom(newRoom);
            roomDAL.AddRoom(newRoom);
            editWindow.RoomsList.Add(newRoom);
        }
        internal void DeleteFeature(object obj)
        {
            if (!(obj is Equipment feature))
            {
                _ = MessageBox.Show("Select one feature!", "Fail!", MessageBoxButton.OK);
                return;
            }
            EquipmentDAL.DeleteFeature(feature.EquipmentID, editWindow.SelectedItem.TypeRoomID);

            editWindow.RoomsList = GetAllRooms();
        }
        internal void AddFeature(object obj)
        {
            string description = obj.ToString();

            if (string.IsNullOrEmpty(description))
            {
                _ = MessageBox.Show("Feature needs to be mentioned!", "Fail!", MessageBoxButton.OK);
                return;
            }

            _ = EquipmentDAL.AddFeature(description, editWindow.SelectedItem.TypeRoomID);
            editWindow.RoomsList = GetAllRooms();
        }
        internal void AddImage()
        {
            string directory = AppDomain.CurrentDomain.BaseDirectory;
            directory = directory.Remove(directory.Length - 10);

            OpenFileDialog openFileDialog = new OpenFileDialog()
            {

                Filter = "Image Files | *.jpg; *.jpeg; *.png;",
                InitialDirectory = directory + @"Pictures\FreePictures"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                string name = "/HotelManagement;Component/Pictures/FreePictures/" + openFileDialog.FileName.Split('\\').Last();
                if (!editWindow.SelectedItem.Pictures.Contains(name))
                {
                    editWindow.SelectedItem.Pictures.Add(name);
                    editWindow.SelectedItem.Pictures = new List<string>(editWindow.SelectedItem.Pictures);
                    roomDAL.AddPicture(name, editWindow.SelectedItem.RoomID);
                }
                else
                {
                    _ = MessageBox.Show("Selected picture is already associated with the room", "Error", MessageBoxButton.OK);
                }
            }
        }
        internal void DeleteImage(object obj)
        {
            string image = obj.ToString();
            if (string.IsNullOrEmpty(image))
            {
                _ = MessageBox.Show("Select one image!", "Fail!", MessageBoxButton.OK);
                return;
            }
            RoomDAL.DeleteImage(image, editWindow.SelectedItem.RoomID);
            editWindow.RoomsList = GetAllRooms();

        }
        internal void DeleteRoom(object obj)
        {
            if (!(obj is Room selectedRoom))
            {
                _ = MessageBox.Show("Select one room!", "Fail!", MessageBoxButton.OK);
                return;
            }
            roomDAL.DeleteRoom(selectedRoom);
            editWindow.RoomsList = GetAllRooms();
        }
    }
}
