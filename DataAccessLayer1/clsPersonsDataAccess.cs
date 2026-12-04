using System;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer1
{
    public class clsPersonsDataAccess
    {
        public static bool Person(int PersonID, ref string FirstName, ref string LastName, ref char Gender, ref DateTime DateOfBirth, ref string Email, ref string Phone, ref string Address)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Persons where PersonID = @PersonID";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;

                    FirstName = (string)Reader["FirstName"];
                    LastName = (string)Reader["LastName"];
                    Gender = Convert.ToChar(Reader["Gender"]);
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                    Email = (string)Reader["Email"];
                    Phone = (string)Reader["Phone"];
                    //Address = (string)Reader["Address"];
                    if (Reader["Address"] != DBNull.Value)
                    {
                        Address = (string)Reader["Address"];
                    }
                    else
                    {
                        Address = "";
                    }

                    //ImagePath: allows null in database so we should handle null
                    //if (Reader["ImagePath"] != DBNull.Value)
                    //{
                    //    ImagePath = (string)Reader["ImagePath"];
                    //}
                    //else
                    //{
                    //    ImagePath = string.Empty; // or ImagePath = "";
                    //}

                    Reader.Close();
                }
                else
                {
                    // The record was not found
                    IsFound = false;
                }
            }
            catch (Exception ex1)
            {
                //Console.WriteLine(ex.Message);
                //IsFound = false;
            }
            finally
            {
                Connect.Close();
            }
            return IsFound;
        }

        public static int AddNewPerson(string FirstName, string LastName, char Gender, DateTime DateOfBirth, string Email, string Phone, string Address)
        {
            //this function will return the new Person id if succeeded and -1 if not.
            int PersonID = -1;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = @"insert into Persons (FirstName, LastName, Gender, DateOfBirth, Email, Phone, Address)
                            Values (@FirstName, @LastName, @Gender, @DateOfBirth, @Email, @Phone, @Address);
                            select Scope_Identity();";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@FirstName", FirstName);
            Command.Parameters.AddWithValue("@LastName", LastName);
            Command.Parameters.AddWithValue("@Gender", Gender);
            Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            Command.Parameters.AddWithValue("@Email", Email);
            Command.Parameters.AddWithValue("@Phone", Phone);
            Command.Parameters.AddWithValue("@Address", Address);
            //if (Address != "")
            //{
            //    Command.Parameters.AddWithValue("@Address", Address);
            //}
            //else
            //{
            //    Command.Parameters.AddWithValue("@Address", DBNull.Value);
            //}

            //if (ImagePath != "")
            //    Command.Parameters.AddWithValue("@ImagePath", ImagePath);
            //else
            //    Command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

            try
            {
                Connect.Open();
                object Result = Command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    PersonID = insertedID;
                }
            }
            catch (Exception ex2)
            {
                //Console.WriteLine(ex.Message);
                PersonID = -1;
            }
            finally
            {
                Connect.Close();
            }
            return PersonID;
        }

        public static bool UpdatePersonData(int PersonID, string FirstName, string LastName, char Gender, DateTime DateOfBirth, string Email, string Phone, string Address)
        {
            int Result = 0;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = @"update Persons set
                            FirstName = @FirstName,
                            LastName = @LastName,
                            Gender = @Gender,
                            DateOfBirth = @DateOfBirth, 
                            Email = @Email,
                            Phone = @Phone, 
                            Address = @Address, 
                            where PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@FirstName", FirstName);
            Command.Parameters.AddWithValue("@LastName", LastName);
            Command.Parameters.AddWithValue("@Gender", Gender);
            Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            Command.Parameters.AddWithValue("@Email", Email);
            Command.Parameters.AddWithValue("@Phone", Phone);
            Command.Parameters.AddWithValue("@Address", Address);

            //if (ImagePath != "")
            //    Command.Parameters.AddWithValue("@ImagePath", ImagePath);
            //else
            //    Command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

            try
            {
                Connect.Open();

                Result = Command.ExecuteNonQuery();
            }
            catch (Exception ex3)
            {
                //Console.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                Connect.Close();
            }
            return (Result > 0); // true إذا كان الريزلت اكبر من صفر معناته 
        }

        public static bool DeletePerson(int PersonID)
        {
            int Result = 0;

            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "DELETE FROM Persons WHERE PersonID = @PersonID";

            //string Query = "DELETE FROM Persons " +
            //                "WHERE PersonID = @PersonID";

            //string Query = @"DELETE FROM Persons
            //                 WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();

                Result = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                //Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
            return Result > 0;
        }

        public static DataTable GetAllPersons()
        {
            DataTable dt = new DataTable();

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select * from Persons";

            SqlCommand Command = new SqlCommand(Query, Connect);

            try
            {
                Connect.Open();

                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.HasRows) // إذا كان فيه بيانات
                {
                    dt.Load(Reader); // DataTable حملهم في الـ 
                }
                Reader.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                Connect.Close();
            }
            return dt;
        }

        public static bool IsPersonExist(int PersonID)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Persons where PersonID = @PersonID";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                IsFound = Reader.HasRows;

                Reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                Connect.Close();
            }
            return IsFound;
        }
    }
}
