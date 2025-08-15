using HotelManagement.Models.EntityLayer;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;

namespace HotelManagement.Models.DataAccessLayer
{
    public class OffersDAL
    {
        internal ObservableCollection<Offers> GetAllOffers()
        {
            SqlConnection con = DALHelper.Connection;
            try
            {
                SqlCommand cmd = new SqlCommand("GetAllOffers", con);
                ObservableCollection<Offers> result = new ObservableCollection<Offers>();
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Offers p = new Offers
                    {
                        OfferID = (int)reader[0],
                        TypeRoomID = (int)reader[1],
                        Name = reader.GetString(2),
                        StartDate = reader.GetDateTime(3),
                        FinishDate = reader.GetDateTime(4),
                        TotalPrice = (float)reader.GetDouble(5)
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
        internal int GetActiveOffers(Offers currentOffer)
        {
            SqlConnection con = DALHelper.Connection;
            try
            {
                SqlCommand cmd = new SqlCommand("GetActiveOffers", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter param1 = new SqlParameter("@startdate", currentOffer.StartDate);
                SqlParameter param2 = new SqlParameter("@enddate", currentOffer.FinishDate);
                SqlParameter paramID = new SqlParameter("@typeroomId", currentOffer.TypeRoomID);

                _ = cmd.Parameters.Add(param1);
                _ = cmd.Parameters.Add(param2);
                _ = cmd.Parameters.Add(paramID);
                _ = cmd.Parameters.Add("@result", SqlDbType.Int);

                cmd.Parameters["@result"].Direction = ParameterDirection.Output;
                con.Open();
                _ = cmd.ExecuteNonQuery();

                return (int)cmd.Parameters["@result"].Value;

            }
            finally
            {
                con.Close();
            }
        }
        internal string GetType(int? typeRoomID)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("GetTypeRoom", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramID = new SqlParameter("@typeroomId", typeRoomID);

                _ = cmd.Parameters.Add(paramID);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                string description = "";
                while (reader.Read())
                {
                    description = reader[0].ToString();
                }
                reader.Close();
                return description;
            }
        }
        internal void DeleteOffer(Offers selectedOffer)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("DeleteOffer", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramId = new SqlParameter("@offerID", selectedOffer.OfferID);
                _ = cmd.Parameters.Add(paramId);
                con.Open();
                _ = cmd.ExecuteNonQuery();
            }
        }
        internal static void EditOffer(Offers item)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("EditOffer", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter param0 = new SqlParameter("@offerID", item.OfferID);
                SqlParameter param1 = new SqlParameter("@typeroomID", item.TypeRoomID);
                SqlParameter param2 = new SqlParameter("@name", item.Name);
                SqlParameter param3 = new SqlParameter("@startdate", item.StartDate);
                SqlParameter param4 = new SqlParameter("@finishdate", item.FinishDate);
                SqlParameter param5 = new SqlParameter("@price", item.TotalPrice);
                _ = cmd.Parameters.Add(param0);
                _ = cmd.Parameters.Add(param1);
                _ = cmd.Parameters.Add(param2);
                _ = cmd.Parameters.Add(param3);
                _ = cmd.Parameters.Add(param4);
                _ = cmd.Parameters.Add(param5);
                con.Open();
                _ = cmd.ExecuteNonQuery();
            }
        }
        internal void AddOffer(Offers newOffer)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("AddOffer", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter param1 = new SqlParameter("@typeroomID", newOffer.TypeRoomID);
                SqlParameter param2 = new SqlParameter("@name", newOffer.Name);
                SqlParameter param3 = new SqlParameter("@startdate", newOffer.StartDate);
                SqlParameter param4 = new SqlParameter("@finishdate", newOffer.FinishDate);
                SqlParameter param5 = new SqlParameter("@price", newOffer.TotalPrice);

                _ = cmd.Parameters.Add(param1);
                _ = cmd.Parameters.Add(param2);
                _ = cmd.Parameters.Add(param3);
                _ = cmd.Parameters.Add(param4);
                _ = cmd.Parameters.Add(param5);
                con.Open();
                _ = cmd.ExecuteNonQuery();
            }
        }
        internal List<string> GetAllTypes()
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("GetAllTypes", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                List<string> types = new List<string>();

                while (reader.Read())
                {
                    types.Add(reader["Description"].ToString());
                }
                reader.Close();
                return types;
            }
        }
    }
}
