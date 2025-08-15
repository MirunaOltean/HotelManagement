using HotelManagement.Models.EntityLayer;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace HotelManagement.Models.DataAccessLayer
{
    public class PricesDAL
    {
        internal List<Prices> GetAllPrices()
        {
            SqlConnection con = DALHelper.Connection;
            try
            {
                SqlCommand cmd = new SqlCommand("GetAllPrices", con);
                List<Prices> result = new List<Prices>();
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Prices p = new Prices
                    {
                        PriceID = (int)reader[0],
                        Month = reader[1].ToString(),
                        Price = (float)reader.GetDouble(2),
                        TypeRoomID = (int)reader[3],
                        Deleted = (bool)reader[4]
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
        internal void AddPrice(Prices newPrice)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("AddPrice", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter param1 = new SqlParameter("@typeroomID", newPrice.TypeRoomID);
                SqlParameter param2 = new SqlParameter("@month", newPrice.Month);
                SqlParameter param3 = new SqlParameter("@price", newPrice.Price);

                _ = cmd.Parameters.Add(param1);
                _ = cmd.Parameters.Add(param2);
                _ = cmd.Parameters.Add(param3);
                con.Open();
                _ = cmd.ExecuteNonQuery();
            }
        }
        internal void EditPrice(Prices item)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("EditPrice", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter param0 = new SqlParameter("@priceID", item.PriceID);
                SqlParameter param1 = new SqlParameter("@typeroomID", item.TypeRoomID);
                SqlParameter param2 = new SqlParameter("@month", item.Month);
                SqlParameter param3 = new SqlParameter("@price", item.Price);
                _ = cmd.Parameters.Add(param0);
                _ = cmd.Parameters.Add(param1);
                _ = cmd.Parameters.Add(param2);
                _ = cmd.Parameters.Add(param3);
                con.Open();
                _ = cmd.ExecuteNonQuery();
            }
        }
        internal void DeletePrice(Prices selectedPrice)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("DeletePrice", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramId = new SqlParameter("@priceID", selectedPrice.PriceID);
                _ = cmd.Parameters.Add(paramId);
                con.Open();
                _ = cmd.ExecuteNonQuery();
            }
        }
    }
}
