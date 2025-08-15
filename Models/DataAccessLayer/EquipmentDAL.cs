using System.Data;
using System.Data.SqlClient;

namespace HotelManagement.Models.DataAccessLayer
{
    public class EquipmentDAL
    {
        internal static void DeleteFeature(int? equipmentID, int? typeRoomID)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("DeleteFeature", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramId = new SqlParameter("@typeroomID", typeRoomID);
                SqlParameter paramId2 = new SqlParameter("@equipmentID", equipmentID);
                _ = cmd.Parameters.Add(paramId);
                _ = cmd.Parameters.Add(paramId2);
                con.Open();
                _ = cmd.ExecuteNonQuery();

            }
        }
        internal static int? AddFeature(string description, int? typeRoomID)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("AddFeature", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter param1 = new SqlParameter("@typeroomID", typeRoomID);
                SqlParameter param2 = new SqlParameter("@name", description);

                SqlParameter paramId = new SqlParameter("@equipmentId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                _ = cmd.Parameters.Add(param1);
                _ = cmd.Parameters.Add(param2);
                _ = cmd.Parameters.Add(paramId);
                con.Open();
                _ = cmd.ExecuteNonQuery();
                return paramId.Value as int?;
            }
        }
    }
}
