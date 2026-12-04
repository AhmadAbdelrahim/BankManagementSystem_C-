using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer1
{
    public class clsTransferDataAccess
    {
        public static bool GetTransferByID(int transID, ref DateTime Date_Time, ref string s_Account, ref string d_Account, ref double amount, ref double s_Balance, ref double d_Balance, ref string username)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Transfers where TransID = @TransID";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@TransID", transID);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;

                    Date_Time = (DateTime)Reader["Date_Time"];
                    s_Account = (string)Reader["S_Account"];
                    d_Account = (string)Reader["D_Account"];
                    amount = (double)Reader["Amount"];
                    s_Balance = (double)Reader["S_Balance"];
                    d_Balance = (double)Reader["D_Balance"];
                    username = (string)Reader["Username"];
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

        public static bool GetTransferByDate(ref int transID, DateTime Date_Time,  ref string s_Account, ref string d_Account, ref double amount, ref double s_Balance, ref double d_Balance, ref string username)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Transfers where Date_Time = @Date_Time";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@Date_Time", Date_Time);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;

                    transID = (int)Reader["TransID"];
                    s_Account = (string)Reader["S_Account"];
                    d_Account = (string)Reader["D_Account"];
                    amount = (double)Reader["Amount"];
                    s_Balance = (double)Reader["S_Balance"];
                    d_Balance = (double)Reader["D_Balance"];
                    username = (string)Reader["Username"];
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

        public static int AddNewTransfer(DateTime Date_Time, string s_Account, string d_Account, double amount, double s_Balance, double d_Balance, string username)
        {
            //this function will return the new contact id if succeeded and -1 if not.
            int TransID = -1;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = @"insert into Transfers (Date_Time, s_Account, d_Account, amount, s_Balance, d_Balance, username)
                            Values (@Date_Time, @s_Account, @d_Account, @amount, @s_Balance, @d_Balance, @username);
                            select Scope_Identity();";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@Date_Time", Date_Time);
            Command.Parameters.AddWithValue("@S_Account", s_Account);
            Command.Parameters.AddWithValue("@D_Account", d_Account);
            Command.Parameters.AddWithValue("@Amount", amount);
            Command.Parameters.AddWithValue("@S_Balance", s_Balance);
            Command.Parameters.AddWithValue("@D_Balance", d_Balance);
            Command.Parameters.AddWithValue("@Username", username);

            try
            {
                Connect.Open();
                object Result = Command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    TransID = insertedID;
                }
            }
            catch (Exception ex2)
            {
                //Console.WriteLine(ex.Message);
                TransID = -1;
            }
            finally
            {
                Connect.Close();
            }
            return TransID;
        }

        public static bool UpdateTransfer(int TransID, DateTime Date_Time, string s_Account, string d_Account, double amount, double s_Balance, double d_Balance, string username)
        {
            int Result = 0;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = @"update Transfers set
                                    Date_Time = @Date_Time, 
                                    s_Account = @S_Account, 
                                    d_Account = @D_Account, 
                                    amount = @Amount, 
                                    s_Balance = @S_Balance, 
                                    d_Balance = @D_Balance,
                                    username = @Username,
                                    where TransID = @TransID";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@TransID", TransID);
            Command.Parameters.AddWithValue("@Date_Time", Date_Time);
            Command.Parameters.AddWithValue("@S_Account", s_Account);
            Command.Parameters.AddWithValue("@D_Account", d_Account);
            Command.Parameters.AddWithValue("@Amount", amount);
            Command.Parameters.AddWithValue("@S_Balance", s_Balance);
            Command.Parameters.AddWithValue("@D_Balance", d_Balance);
            Command.Parameters.AddWithValue("@Username", username);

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

        public static bool DeleteTransferg(int TransID)
        {
            int Result = 0;

            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "DELETE FROM Transfers WHERE TransID = @TransID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TransID", TransID);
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

        public static DataTable GetAllTransfer()
        {
            DataTable dt = new DataTable();

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            //string Query = "select * from Registers order by JobName";
            string Query = "select * from Transfers";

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

        public static bool IsRegExist(int RegID)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Registers where RegID = @RegID";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@RegID", RegID);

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

        public static bool IsRegExist(DateTime Date_Time)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Registers where Date_Time = @Date_Time";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@Date_Time", Date_Time);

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
