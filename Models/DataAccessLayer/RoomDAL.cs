using HotelManagement.Models.EntityLayer;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;

namespace HotelManagement.Models.DataAccessLayer
{
    public class RoomDAL
    {
        public ObservableCollection<Room> GetAllRooms()
        {
            SqlConnection con = DALHelper.Connection;
            try
            {
                SqlCommand cmd = new SqlCommand("GetAllRooms", con);
                ObservableCollection<Room> result = new ObservableCollection<Room>();
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Room p = new Room
                    {
                        RoomID = (int)reader[0],
                        TypeRoomID = (int)reader[1]
                    };
                    result.Add(p);
                }
                reader.Close();
                return result;
            }
            finally
            {
                con.Close();
            }
        }
        internal Room GetTypeRoom(Room room)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("GetTypeRoom", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramID = new SqlParameter("@typeroomId", room.TypeRoomID);

                _ = cmd.Parameters.Add(paramID);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    room.Description = reader[0].ToString();
                    room.Price = float.Parse(reader[1].ToString());
                }
                reader.Close();
                return room;
            }
        }
        internal Room GetEquipmentForRoom(Room room)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("GetEquipmentForRoom", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramID = new SqlParameter("@typeroomId", room.TypeRoomID);

                _ = cmd.Parameters.Add(paramID);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                room.RoomEquipment = new List<Equipment>();
                while (reader.Read())
                {
                    room.RoomEquipment.Add(new Equipment()
                    {
                        EquipmentID = (int)reader[0],
                        Name = reader[1].ToString(),
                        Deleted = (bool)reader[2]
                    });
                }
                reader.Close();
                return room;
            }
        }
        internal ObservableCollection<Room> GetFreeRooms(List<DateTime> date)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("GetFreeRooms", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter start = new SqlParameter("@startdate", date[0]);
                SqlParameter end = new SqlParameter("@enddate", date[1]);

                ObservableCollection<Room> result = new ObservableCollection<Room>();
                _ = cmd.Parameters.Add(start);
                _ = cmd.Parameters.Add(end);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Room p = new Room
                    {
                        RoomID = (int)reader[0],
                        TypeRoomID = (int)reader[1]
                    };
                    result.Add(p);
                }

                reader.Close();
                return result;
            }
        }
        internal void AddRoom(Room newRoom)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("AddRoom", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter param1 = new SqlParameter("@typeroomID", newRoom.TypeRoomID);

                SqlParameter paramId = new SqlParameter("@roomId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                _ = cmd.Parameters.Add(param1);
                _ = cmd.Parameters.Add(paramId);
                con.Open();
                _ = cmd.ExecuteNonQuery();
                newRoom.RoomID = paramId.Value as int?;
            }
        }
        public List<string> GetAllPicturesForARoom(int? ID)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("GetAllPicturesForARoom", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramID = new SqlParameter("@roomId", ID);

                List<string> pictures = new List<string>();
                _ = cmd.Parameters.Add(paramID);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    pictures.Add(reader["Photo"].ToString());
                }

                reader.Close();
                return pictures;
            }
        }
        internal void AddPicture(string name, int? roomID)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("AddPicture", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter param1 = new SqlParameter("@roomID", roomID);
                SqlParameter param2 = new SqlParameter("@name", name);

                _ = cmd.Parameters.Add(param1);
                _ = cmd.Parameters.Add(param2);
                con.Open();
                _ = cmd.ExecuteNonQuery();
            }
        }
        internal List<Tuple<string, int[]>> GetRoomsByType(DateTime start, DateTime end)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("RoomsByType", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter startdate = new SqlParameter("@startdate", start);
                SqlParameter enddate = new SqlParameter("@enddate", end);
                _ = cmd.Parameters.Add(startdate);
                _ = cmd.Parameters.Add(enddate);

                List<Tuple<string, int[]>> rooms = new List<Tuple<string, int[]>>() {
                    new Tuple<string,int[]>("Single Room", new int[]{0 } ),
                    new Tuple<string,int[]>("Double Room", new int[]{0 } ),
                    new Tuple<string,int[]>("Apartment", new int[]{0 } ),};
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int id = (int)reader["TypeRoomID"];
                    int n = (int)reader["Nr"];
                    int[] numbers = new int[n + 1];
                    for (int i = 0; i <= n; i++)
                    {
                        numbers[i] = i;
                    }
                    rooms[index: id - 1] = new Tuple<string, int[]>(reader["Description"].ToString(), numbers);
                }
                reader.Close();
                return rooms;
            }
        }
        internal void DeleteRoom(Room selectedRoom)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("DeleteRoom", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramId = new SqlParameter("@roomID", selectedRoom.RoomID);
                _ = cmd.Parameters.Add(paramId);
                con.Open();
                _ = cmd.ExecuteNonQuery();
            }
        }
        internal static void DeleteImage(string image, int? roomID)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("DeletePicture", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramId = new SqlParameter("@roomID", roomID);
                SqlParameter paramId2 = new SqlParameter("@name", image);
                _ = cmd.Parameters.Add(paramId);
                _ = cmd.Parameters.Add(paramId2);
                con.Open();
                _ = cmd.ExecuteNonQuery();
            }
        }
    }
}
