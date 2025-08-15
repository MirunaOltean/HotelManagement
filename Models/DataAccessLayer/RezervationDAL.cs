using HotelManagement.Models.EntityLayer;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;

namespace HotelManagement.Models.DataAccessLayer
{
    public class RezervationDAL
    {
        public ObservableCollection<Rezervation> GetAllRezervations(Person person)
        {
            SqlConnection con = DALHelper.Connection;
            try
            {
                SqlCommand cmd = new SqlCommand("GetAllRezervations", con);
                ObservableCollection<Rezervation> result = new ObservableCollection<Rezervation>();
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@typeID", person.TypeID);
                SqlParameter param2 = new SqlParameter("@personID", person.PersonID);
                _ = cmd.Parameters.Add(param1);
                _ = cmd.Parameters.Add(param2);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Rezervation p = new Rezervation
                    {
                        RezervationID = (int)reader[0],
                        StatusID = (int)reader[1],
                        PersonID = (int)reader[2],
                        StartDate = reader.GetDateTime(3),
                        FinishDate = reader.GetDateTime(4),
                        TotalPrice = (float)reader.GetDouble(5),
                        Deleted = reader.GetBoolean(6),
                        Status = GetStatus((int)reader[1])
                    };
                    if (reader[7].ToString() != "")
                    {
                        p.OfferID = (int)reader[7];
                    }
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
        internal void RoomsRezerve(Rezervation rezervation, List<int> selectedRooms)
        {
            for (int i = 0; i < selectedRooms.Count; i++)
            {
                if (selectedRooms[i] > 0)
                {
                    using (SqlConnection con = DALHelper.Connection)
                    {
                        SqlCommand cmd = new SqlCommand("RoomRezerved", con)
                        {
                            CommandType = CommandType.StoredProcedure
                        };
                        SqlParameter param1 = new SqlParameter("@rezervationID", rezervation.RezervationID);
                        SqlParameter param2 = new SqlParameter("@typeRoomID", i + 1);
                        SqlParameter param3 = new SqlParameter("@startdate", rezervation.StartDate);
                        SqlParameter param4 = new SqlParameter("@enddate", rezervation.FinishDate);
                        _ = cmd.Parameters.Add(param1);
                        _ = cmd.Parameters.Add(param2);
                        _ = cmd.Parameters.Add(param3);
                        _ = cmd.Parameters.Add(param4);
                        con.Open();
                        _ = cmd.ExecuteNonQuery();
                    }
                }
            }
        }
        internal void ServicesRezerve(int? rezervationID, List<string> servicesSelected)
        {
            for (int i = 0; i < servicesSelected.Count; i++)
            {
                using (SqlConnection con = DALHelper.Connection)
                {
                    SqlCommand cmd = new SqlCommand("ServiceRezerved", con)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    SqlParameter param2 = new SqlParameter("@service", servicesSelected[i]);
                    SqlParameter param1 = new SqlParameter("@rezervationID", rezervationID);

                    _ = cmd.Parameters.Add(param1);
                    _ = cmd.Parameters.Add(param2);
                    con.Open();
                    _ = cmd.ExecuteNonQuery();
                }
            }
        }
        internal int? Rezerve(Person currentPerson, Rezervation currentRezervation)
        {
            if (currentRezervation.RezervationID == -1)
            {
                using (SqlConnection con = DALHelper.Connection)
                {
                    SqlCommand cmd = new SqlCommand("NewRezervation", con)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    SqlParameter param1 = new SqlParameter("@statusID", currentRezervation.StatusID);
                    SqlParameter param2 = new SqlParameter("@personID", currentPerson.PersonID);
                    SqlParameter param3 = new SqlParameter("@startdate", currentRezervation.StartDate);
                    SqlParameter param4 = new SqlParameter("@enddate", currentRezervation.FinishDate);
                    SqlParameter param5 = new SqlParameter("@totalprice", currentRezervation.TotalPrice);
                    SqlParameter param6 = new SqlParameter("@offerID", currentRezervation.OfferID);

                    SqlParameter paramId = new SqlParameter("@rezervationID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    _ = cmd.Parameters.Add(param1);
                    _ = cmd.Parameters.Add(param2);
                    _ = cmd.Parameters.Add(param3);
                    _ = cmd.Parameters.Add(param4);
                    _ = cmd.Parameters.Add(param5);
                    _ = cmd.Parameters.Add(param6);
                    _ = cmd.Parameters.Add(paramId);
                    con.Open();
                    _ = cmd.ExecuteNonQuery();

                    return int.Parse(cmd.Parameters["@rezervationID"].Value.ToString());
                }
            }
            return currentRezervation.RezervationID;
        }
        public string GetStatus(int? ID)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("GetStatus", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramID = new SqlParameter("@statusId", ID);

                _ = cmd.Parameters.Add(paramID);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                string status = "";
                while (reader.Read())
                {
                    status = reader["Status"].ToString();
                }

                reader.Close();
                return status;
            }
        }
        public int? GetStatusID(string status)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("GetStatusID", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramID = new SqlParameter("@status", status);

                _ = cmd.Parameters.Add(paramID);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                int statusID = -1;
                while (reader.Read())
                {
                    statusID = int.Parse(reader["StatusID"].ToString());
                }

                return statusID;
            }
        }
        internal void SaveRezervationStatus(Rezervation item)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("SaveRezervationStatus", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter param1 = new SqlParameter("@statusID", GetStatusID(item.Status));
                SqlParameter param2 = new SqlParameter("@rezervationID", item.RezervationID);

                _ = cmd.Parameters.Add(param1);
                _ = cmd.Parameters.Add(param2);
                con.Open();
                _ = cmd.ExecuteNonQuery();
            }

        }
    }
}
