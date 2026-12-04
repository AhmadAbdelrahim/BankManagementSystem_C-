using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;


namespace DataAccessLayer1
{
    public class clsJobsDataAccess
    {
        public static bool GetJobInfoByID(int JobID, ref string JobName, ref int DepID)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Jobs where JobID = @JobID";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@JobID", JobID);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;

                    JobName = (string)Reader["JobName"];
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

        public static bool GetJobInfoByName(string JobName, ref int JobID, ref int DepID)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Jobs where JobName = @JobName";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@JobName", JobName);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;

                    JobID = (int)Reader["JobID"];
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

        public static int AddNewJob(string JobName, int DepID)
        {
            //this function will return the new contact id if succeeded and -1 if not.
            int JobID = -1;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = @"insert into Jobs (JobName, DepID)
                            Values (@JobName, @DepID);
                            select Scope_Identity();";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@JobName", JobName);
            Command.Parameters.AddWithValue("@DepID", DepID);

            try
            {
                Connect.Open();
                object Result = Command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    JobID = insertedID;
                }
            }
            catch (Exception ex2)
            {
                //Console.WriteLine(ex.Message);
                JobID = -1;
            }
            finally
            {
                Connect.Close();
            }
            return JobID;
        }

        public static bool UpdateJob(int JobID, string JobName, int DepID)
        {
            int Result = 0;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = @"update Jobs set JobName = @JobName, DepID = @DepID where JobID = @JobID";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@JobID", JobID);
            Command.Parameters.AddWithValue("@JobName", JobName);
            Command.Parameters.AddWithValue("@DepID", DepID);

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

        public static bool DeleteJob(int JobID)
        {
            int Result = 0;

            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "DELETE FROM Jobs WHERE JobID = @JobID";

            //string Query = "DELETE FROM Jobs " +
            //                "WHERE JobID = @JobID";

            //string Query = @"DELETE FROM Jobs
            //                 WHERE JobID = @JobID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@JobID", JobID);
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

        public static DataTable GetAllJobs()
        {
            DataTable dt = new DataTable();

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            //string Query = "select * from Jobs order by JobName";
            string Query = "select * from Jobs";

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

        public static bool IsJobExist(int JobID)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Jobs where JobID = @JobID";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@JobID", JobID);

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

        public static bool IsJobExist(string JobName)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Jobs where JobName = @JobName";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@JobName", JobName);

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
