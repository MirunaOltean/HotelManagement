using HotelManagement.Models.EntityLayer;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;

namespace HotelManagement.Models.DataAccessLayer
{
    public class PersonDAL
    {
        public ObservableCollection<Person> GetAllPersons()
        {
            SqlConnection con = DALHelper.Connection;
            try
            {
                SqlCommand cmd = new SqlCommand("GetAllPersons", con);
                ObservableCollection<Person> result = new ObservableCollection<Person>();
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Person p = new Person
                    {
                        PersonID = (int)reader[0],//reader.GetInt(0);
                        FirstName = reader.GetString(1),//reader[1].ToString();
                        LastName = reader.GetString(2),
                        Password = reader.GetString(3),
                        TypeID = (int)reader[4]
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
        internal List<string> GetPersonTypes()
        {
            SqlConnection con = DALHelper.Connection;
            try
            {
                SqlCommand cmd = new SqlCommand("GetPersonTypes", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                List<string> result = new List<string>();

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(reader.GetString(0));
                }
                reader.Close();
                return result;
            }
            finally
            {
                con.Close();
            }
        }
        public Person AddPerson(Person Person)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("AddPerson", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramFirstName = new SqlParameter("@firstname", Person.FirstName);
                SqlParameter paramLastName = new SqlParameter("@lastname", Person.LastName);
                SqlParameter paramPassword = new SqlParameter("@password", Person.Password);
                SqlParameter paramType = new SqlParameter("@type", Person.Type);

                SqlParameter paramIdPerson = new SqlParameter("@persId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                SqlParameter paramIdType = new SqlParameter("@typeId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                _ = cmd.Parameters.Add(paramFirstName);
                _ = cmd.Parameters.Add(paramLastName);
                _ = cmd.Parameters.Add(paramPassword);
                _ = cmd.Parameters.Add(paramType);
                _ = cmd.Parameters.Add(paramIdPerson);
                _ = cmd.Parameters.Add(paramIdType);
                con.Open();
                _ = cmd.ExecuteNonQuery();
                Person.PersonID = paramIdPerson.Value as int?;
                Person.TypeID = paramIdType.Value as int?;
                return Person;
            }
        }
        public void DeletePerson(Person Person)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("DeletePerson", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramIdPerson = new SqlParameter("@id", Person.PersonID);
                _ = cmd.Parameters.Add(paramIdPerson);
                con.Open();
                _ = cmd.ExecuteNonQuery();
            }
        }
        public void ModifyPerson(Person Person)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("ModifyPerson", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramIdPerson = new SqlParameter("@persID", Person.PersonID);
                SqlParameter paramFirstName = new SqlParameter("@firstname", Person.FirstName);
                SqlParameter paramLastName = new SqlParameter("@lastname", Person.LastName);
                SqlParameter paramPassword = new SqlParameter("@password", Person.Password);
                SqlParameter paramTypeID = new SqlParameter("@typeId", Person.TypeID);

                _ = cmd.Parameters.Add(paramIdPerson);
                _ = cmd.Parameters.Add(paramFirstName);
                _ = cmd.Parameters.Add(paramLastName);
                _ = cmd.Parameters.Add(paramPassword);
                _ = cmd.Parameters.Add(paramTypeID);
                con.Open();
                _ = cmd.ExecuteNonQuery();
            }
        }
        public Person CheckPerson(Person Person)
        {
            using (SqlConnection con = DALHelper.Connection)
            {
                SqlCommand cmd = new SqlCommand("CheckPerson", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter paramFirstName = new SqlParameter("@firstname", Person.FirstName);
                SqlParameter paramLastName = new SqlParameter("@lastname", Person.LastName);
                SqlParameter paramPassword = new SqlParameter("@pw", Person.Password);

                _ = cmd.Parameters.Add(paramFirstName);
                _ = cmd.Parameters.Add(paramLastName);
                _ = cmd.Parameters.Add(paramPassword);
                _ = cmd.Parameters.Add("@type", SqlDbType.NVarChar, 30);
                _ = cmd.Parameters.Add("@typeID", SqlDbType.Int);
                _ = cmd.Parameters.Add("@PersonID", SqlDbType.Int);

                cmd.Parameters["@type"].Direction = ParameterDirection.Output;
                cmd.Parameters["@typeID"].Direction = ParameterDirection.Output;
                cmd.Parameters["@PersonID"].Direction = ParameterDirection.Output;
                con.Open();
                _ = cmd.ExecuteNonQuery();

                if (cmd.Parameters["@typeID"].Value.ToString() != "")
                {
                    Person.TypeID = (int)cmd.Parameters["@typeID"].Value;
                    Person.Type = cmd.Parameters["@type"].Value.ToString();
                    Person.PersonID = (int)cmd.Parameters["@PersonID"].Value;
                }
                return Person;
            }
        }
    }
}
