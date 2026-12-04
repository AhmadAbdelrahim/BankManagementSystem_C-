using System;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer1
{
    public class clsDepartmentsDataAccess
    {
        public static bool GetDepartmentInfoByID(int DepID, ref string DepartName)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Departments where DepID = @DepID";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@DepID", DepID);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;

                    DepartName = (string)Reader["DepartName"];                   
                }
                else
                {
                    // The record was not found
                    IsFound = false;
                }

                Reader.Close();
            }
            catch (Exception ex1)
            {
                //Console.WriteLine(ex.Message);
                IsFound = false;
            }
            finally
            {
                Connect.Close();
            }
            return IsFound;
        }

        public static bool GetDepartmentInfoByName(string DepartName, ref int DepID)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Departments where DepartName = @DepartName";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@DepartName", DepartName);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;

                    DepID = (int)Reader["DepID"];                    
                }
                else
                {
                    // The record was not found
                    IsFound = false;
                }
                Reader.Close();
            }
            catch (Exception ex1)
            {
                //Console.WriteLine(ex.Message);
                IsFound = false;
            }
            finally
            {
                Connect.Close();
            }
            return IsFound;
        }

        public static int AddNewDepartment(string DepartName)
        {
            //this function will return the new contact id if succeeded and -1 if not.
            int DepID = -1;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = @"insert into Departments (DepartName)
                            Values (@DepartName);
                            select Scope_Identity();";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@DepartName", DepartName);            

            try
            {
                Connect.Open();
                object Result = Command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    DepID = insertedID;
                }
            }
            catch (Exception ex2)
            {
                //Console.WriteLine(ex.Message);
                DepID = -1;
            }
            finally
            {
                Connect.Close();
            }
            return DepID;
        }

        public static bool UpdateDepartment(int DepID, string DepartName)
        {
            int Result = 0;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = @"update Departments set DepartName = @DepartName where DepID = @DepID";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@DepID", DepID);
            Command.Parameters.AddWithValue("@DepartName", DepartName);
            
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

        public static bool DeleteDepartment(int DepID)
        {
            int Result = 0;

            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "DELETE FROM Departments WHERE DepID = @DepID";

            //string Query = "DELETE FROM Countries " +
            //                "WHERE CountryID = @CountryID";

            //string Query = @"DELETE FROM Countries
            //                 WHERE CountryID = @CountryID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@DepID", DepID);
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

        public static DataTable GetAllDepartments()
        {
            DataTable dt = new DataTable();

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            //string Query = "select * from Departments order by DepartName";
            string Query = "select * from Departments";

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

        public static bool IsDepartmentExist(int DepID)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Departments where DepID = @DepID";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@DepID", DepID);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                IsFound = Reader.HasRows;

                Reader.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine($"Error: {ex.Message}");
                IsFound = false;
            }
            finally
            {
                Connect.Close();
            }
            return IsFound;
        }

        public static bool IsDepartmentExist(string DepartName)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Departments where DepartName = @DepartName";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@DepartName", DepartName);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                IsFound = Reader.HasRows;

                Reader.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine($"Error: {ex.Message}");
                IsFound = false;
            }
            finally
            {
                Connect.Close();
            }
            return IsFound;
        }
    }
}