using HotelManagement.Models.EntityLayer;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;

namespace HotelManagement.Models.DataAccessLayer
{
    public class ServiceDAL
    {
        public ObservableCollection<AdditionalServices> GetAllServices()
        {
            SqlConnection con = DALHelper.Connection;
            try
            {
                SqlCommand cmd = new SqlCommand("GetAllServices", con);
                ObservableCollection<AdditionalServices> result = new ObservableCollection<AdditionalServices>();
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    AdditionalServices p = new AdditionalServices
                    {
                        ServiceID = (int)reader[0],
                        Name = reader[1].ToString(),
                        Deleted = (bool)reader[2],
                        Price = (float)reader.GetDouble(3)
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

        internal void AddService(AdditionalServices newService)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("AddService", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter param1 = new SqlParameter("@name", newService.Name);
                SqlParameter param2 = new SqlParameter("@price", newService.Price);

                _ = cmd.Parameters.Add(param1);
                _ = cmd.Parameters.Add(param2);

                con.Open();
                _ = cmd.ExecuteNonQuery();
            }
        }

        internal void EditService(AdditionalServices item)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("EditService", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter param0 = new SqlParameter("@serviceID", item.ServiceID);
                SqlParameter param1 = new SqlParameter("@name", item.Name);
                SqlParameter param2 = new SqlParameter("@price", item.Price);
                _ = cmd.Parameters.Add(param0);
                _ = cmd.Parameters.Add(param1);
                _ = cmd.Parameters.Add(param2);
                con.Open();
                _ = cmd.ExecuteNonQuery();
            }
        }

        internal void DeleteService(AdditionalServices selectedService)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("DeleteService", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramId = new SqlParameter("@serviceID", selectedService.ServiceID);
                _ = cmd.Parameters.Add(paramId);
                con.Open();
                _ = cmd.ExecuteNonQuery();
            }
        }
    }
}
