using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer1
{
    public class clsCurrenciesDataAccess
    {
        public static bool GetCurrencyByCurrencyID(int CurrencyID, ref string CountryName, ref string Code, ref string CurrencyName, ref double Rate)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Currencies where CurrencyID = @CurrencyID";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@CurrencyID", CurrencyID);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;

                    CountryName = Convert.ToString(Reader["CountryName"]);
                    Code = (string)Reader["Code"];
                    CurrencyName = (string)Reader["CurrencyName"];
                    Rate = Convert.ToDouble(Reader["Rate_1$"]);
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

        public static bool GetCurrencyByCountryName(string CountryName , ref int CurrencyID, ref string Code, ref string CurrencyName, ref double Rate)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Currencies where CountryName = @CountryName";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;

                    CurrencyID = (int)Reader["CurrencyID"];
                    Code = (string)Reader["Code"];
                    CurrencyName = (string)Reader["CurrencyName"];
                    Rate = Convert.ToDouble(Reader["Rate_1$"]);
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

        public static bool GetCurrencyByCode(string Code, ref int CurrencyID, ref string CountryName, ref string CurrencyName, ref double Rate)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Currencies where Code = @Code";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@Code", Code);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;

                    CurrencyID = (int)Reader["CurrencyID"];
                    CountryName = (string)Reader["CountryName"];
                    CurrencyName = (string)Reader["CurrencyName"];
                    Rate = Convert.ToDouble(Reader["Rate_1$"]);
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
                //IsFound = false;
            }
            finally
            {
                Connect.Close();
            }
            return IsFound;
        }

        public static int AddNewCurrency(string CountryName, string Code, string CurrencyName, double Rate)
        {
            //this function will return the new contact id if succeeded and -1 if not.
            int CurrencyID = -1;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = @"insert into Currencies (CountryName, Code, CurrencyName, Rate_1$)
                            Values (@CountryName, @Code, @CurrencyName, @Rate_1$);
                            select Scope_Identity();";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@CountryName", CountryName);
            Command.Parameters.AddWithValue("@Code", Code);
            Command.Parameters.AddWithValue("@CurrencyName", CurrencyName);
            Command.Parameters.AddWithValue("@Rate_1$", Rate);

            try
            {
                Connect.Open();
                object Result = Command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    CurrencyID = insertedID;
                }
            }
            catch (Exception ex2)
            {
                //Console.WriteLine(ex.Message);
                CurrencyID = -1;
            }
            finally
            {
                Connect.Close();
            }
            return CurrencyID;
        }

        public static bool UpdateCurrency(int CurrencyID, string CountryName, string Code, string CurrencyName, double Rate)
        {
            int Result = 0;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = @"update Currencies set CountryName = @CountryName, Code = @Code, CurrencyName = @CurrencyName, Rate_1$ = @Rate_1$ where CurrencyID = @CurrencyID";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@CurrencyID", CurrencyID);
            Command.Parameters.AddWithValue("@CountryName", CountryName);
            Command.Parameters.AddWithValue("@Code", Code);
            Command.Parameters.AddWithValue("@CurrencyName", CurrencyName);
            Command.Parameters.AddWithValue("@Rate_1$", Rate);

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

        public static bool DeleteCurrency(int CurrencyID)
        {
            int Result = 0;

            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "DELETE FROM Currencies WHERE CurrencyID = @CurrencyID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@CurrencyID", CurrencyID);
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

        public static DataTable GetAllCurrencies()
        {
            DataTable dt = new DataTable();

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            //string Query = "select * from Jobs order by JobName";
            string Query = "select * from Currencies";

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

        public static DataTable GetCurrencyByCode(string code)
        {
            DataTable dataTable = new DataTable();

            SqlConnection conn = new SqlConnection(clsConnectionSettings.ConnectionString);

            string query = @"SELECT * from Currencies
                            WHERE Code LIKE '%' + @Code + '%'";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Code", code);

            try
            {
                conn.Open();

                SqlDataReader Reader = cmd.ExecuteReader();

                if (Reader.HasRows) // إذا كان فيه بيانات
                {
                    dataTable.Load(Reader); // DataTable حملهم في الـ 
                }
                Reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }
            return dataTable;
        }

        public static DataTable GetCurrencyByCountry(string countryname)
        {
            DataTable dataTable = new DataTable();

            SqlConnection conn = new SqlConnection(clsConnectionSettings.ConnectionString);

            string query = @"SELECT * from Currencies
                            WHERE CountryName LIKE '%' + @CountryName + '%'";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CountryName", countryname);

            try
            {
                conn.Open();

                SqlDataReader Reader = cmd.ExecuteReader();

                if (Reader.HasRows) // إذا كان فيه بيانات
                {
                    dataTable.Load(Reader); // DataTable حملهم في الـ 
                }
                Reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }
            return dataTable;
        }

        public static bool IsCurrencyExist(int CurrencyID)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Currencies where CurrencyID = @CurrencyID";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@CurrencyID", CurrencyID);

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

        public static bool IsCountryNameExist(string CountryName)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Currencies where CountryName = @CountryName";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@CountryName", CountryName);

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

        public static bool IsCurrencyCodeExist(string Code)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Currencies where Code = @Code";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@Code", Code);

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
