using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Versioning;

namespace DataAccessLayer1
{
    public class clsClientsDataAccess
    {
        public static bool Client(int ClientID, ref string AccountNumber, ref string Pincode, ref string Name, ref string Email, ref string Phone, ref double Balance, ref string ImagePath)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Clients where ClientID = @ClientID";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@ClientID", ClientID);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;

                    AccountNumber = (string)Reader["AccountNumber"];
                    Pincode = (string)Reader["Pincode"];
                    Name = (string)Reader["Name"];
                    Email = (string)Reader["Email"];
                    Phone = (string)Reader["Phone"];
                    Balance = (double)Reader["Balance"];
                    
                    //ImagePath: allows null in database so we should handle null
                    if (Reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)Reader["ImagePath"];
                    }
                    else
                    {
                        ImagePath = string.Empty; // or ImagePath = "";
                    }
                
                    Reader.Close();
                }
                else
                {
                    // The record was not found
                    IsFound = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //IsFound = false;
            }
            finally
            {
                Connect.Close();
            }
            return IsFound;
        }

        public static bool ClientByAccountNumber(ref int ClientID, string AccountNumber, ref string Pincode, ref string Name, ref string Email, ref string Phone, ref double Balance, ref string ImagePath)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Clients where AccountNumber = @AccountNumber";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@AccountNumber", AccountNumber);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;
                    ClientID = (int)Reader["ClientID"];
                    Pincode = (string)Reader["Pincode"];
                    Name = (string)Reader["Name"];
                    Email = (string)Reader["Email"];
                    Phone = (string)Reader["Phone"];
                    Balance = Convert.ToDouble(Reader["Balance"]);
                    //ImagePath: allows null in database so we should handle null
                    if (Reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)Reader["ImagePath"];
                    }
                    else
                    {
                        ImagePath = string.Empty; // or ImagePath = "";
                    }

                    Reader.Close();
                }
                else
                {
                    // The record was not found
                    IsFound = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //IsFound = false;
            }
            finally
            {
                Connect.Close();
            }
            return IsFound;
        }

        public static bool ClientByName(ref int ClientID, ref string AccountNumber, ref string Pincode, string Name, ref string Email, ref string Phone, ref double Balance, ref string ImagePath)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Clients where Name = @Name";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@Name", Name);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;
                    ClientID = (int)Reader["ClientID"];
                    AccountNumber = (string)Reader["AccountNumber"];
                    Pincode = (string)Reader["Pincode"];
                    //Name = (string)Reader["Name"];
                    Email = (string)Reader["Email"];
                    Phone = (string)Reader["Phone"];
                    Balance = Convert.ToDouble(Reader["Balance"]);
                    //ImagePath: allows null in database so we should handle null
                    if (Reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)Reader["ImagePath"];
                    }
                    else
                    {
                        ImagePath = string.Empty; // or ImagePath = "";
                    }

                    Reader.Close();
                }
                else
                {
                    // The record was not found
                    IsFound = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //IsFound = false;
            }
            finally
            {
                Connect.Close();
            }
            return IsFound;
        }

        public static int AddNewClient(string AccountNumber, string Pincode, string Name, string Email, string Phone, double Balance, string ImagePath)
        {
            //this function will return the new Client id if succeeded and -1 if not.
            int ClientID = -1;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = @"insert into Clients 
                            (AccountNumber, Pincode, Name, Email, Phone, Balance, ImagePath)
                            Values (@AccountNumber, @Pincode, @Name, @Email, @Phone, @Balance, @ImagePath);
                            select Scope_Identity();";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@AccountNumber", AccountNumber);
            Command.Parameters.AddWithValue("@Pincode", Pincode);
            Command.Parameters.AddWithValue("@Name", Name);
            Command.Parameters.AddWithValue("@Email", Email);
            Command.Parameters.AddWithValue("@Phone", Phone);
            Command.Parameters.AddWithValue("@Balance", Balance);

            if (ImagePath != "")
                Command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                Command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

            try
            {
                Connect.Open();
                object Result = Command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    ClientID = insertedID;
                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine(ex.Message);
                ClientID = -1;
            }
            finally
            {
                Connect.Close();
            }
            return ClientID;
        }

        public static bool UpdateClientData(int ClientID, string AccountNumber, string Pincode, string Name, string Email, string Phone, double Balance, string ImagePath)
        {
            int Result = 0;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = @"update Clients set                            
                            AccountNumber = @AccountNumber,
                            Pincode = @Pincode,
                            Name = @Name,
                            Email = @Email,
                            Phone = @Phone,
                            Balance = @Balance,
                            ImagePath = @ImagePath
                            where ClientID = @ClientID";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@ClientID", ClientID);            
            Command.Parameters.AddWithValue("@AccountNumber", AccountNumber);
            Command.Parameters.AddWithValue("@Pincode", Pincode);
            Command.Parameters.AddWithValue("@Name", Name);
            Command.Parameters.AddWithValue("@Email", Email);
            Command.Parameters.AddWithValue("@Phone", Phone);
            Command.Parameters.AddWithValue("@Balance", Balance);
            
            if (ImagePath != "")
                Command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                Command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

            try
            {
                Connect.Open();

                Result = Command.ExecuteNonQuery();
            }
            catch (Exception ex)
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

        public static bool DeleteClient(int ClientID)
        {
            int Result = 0;

            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "DELETE FROM Clients WHERE ClientID = @ClientID";

            //string Query = "DELETE FROM Persons " +
            //                "WHERE PersonID = @PersonID";

            //string Query = @"DELETE FROM Persons
            //                 WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ClientID", ClientID);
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

        public static bool DeleteClient(string AccNum)
        {
            int Result = 0;

            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "DELETE FROM Clients WHERE AccountNumber = @AccountNumber";

            //string Query = "DELETE FROM Persons " +
            //                "WHERE PersonID = @PersonID";

            //string Query = @"DELETE FROM Persons
            //                 WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@AccountNumber", AccNum);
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

        public static DataTable GetAllClients()
        {
            DataTable dt = new DataTable();

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = @"SELECT * from Clients";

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

        public static DataTable GetClientByAccountNumber(string AccNum)
        {
            DataTable dataTable = new DataTable();

            SqlConnection conn = new SqlConnection(clsConnectionSettings.ConnectionString);

            string query = @"SELECT * from Clients
                            WHERE AccountNumber LIKE '%' + @AccountNumber + '%'";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@AccountNumber", AccNum);
            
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

        public static DataTable GetClientByName(string name)
        {
            DataTable dataTable = new DataTable();

            SqlConnection conn = new SqlConnection(clsConnectionSettings.ConnectionString);

            string query = @"SELECT * from Clients 
                            WHERE Name LIKE '%' + @Name + '%'";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Name", name);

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

        public static DataTable GetClientByBalance(string SearchTerm)
        {
            DataTable dataTable = new DataTable();

            SqlConnection conn = new SqlConnection(clsConnectionSettings.ConnectionString);

            // int, float.. إذا كان البحث الجزئي غير ضروري، استخدم نطاقات رقمية مثل هذا
            //string query = @"SELECT * from Clients
            //                WHERE Balance = @Balance;

            //SqlCommand cmd = new SqlCommand(query, conn);
            //cmd.Parameters.AddWithValue("Balance", Balance);

            /*              
                string.. إذا كان البحث الجزئي ضروري، استخدم النص مثل هذا
                الأداء: تحويل Balance إلى نص (CAST) قد يُبطئ الاستعلام إذا كان الجدول كبيرًا.
                البحث الجزئي سيعمل بشكل صحيح (مثال: إدخال 50 سيعرض 150, 500, 50).
                استخدام COALESCE لتعيين قيمة افتراضية:
              
                 أ. التحقق من أن @SearchTerm فارغ:
                @SearchTerm = '': إذا كان حقل البحث فارغًا، سيتم عرض جميع السجلات دون أي فلترة.

                ب. التحقق من أن @SearchTerm رقمي:
                ISNUMERIC(@SearchTerm) = 1: تأكد أن القيمة المدخلة رقمية لتجنب أخطاء التحويل.

                ج. البحث الجزئي في الرصيد:
                CAST(Balance AS NVARCHAR(20)) LIKE '%' + @SearchTerm + '%': تحويل Balance إلى نص للبحث عن أجزاء من الرقم.
             */
            string query = @" SELECT * FROM Clients
                            WHERE 
                            (COALESCE(@SearchTerm, '') = '' OR 
                            (ISNUMERIC(@SearchTerm) = 1 AND 
                            CAST(Balance AS NVARCHAR(20)) LIKE '%' + @SearchTerm + '%'))";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.Add("@SearchTerm", SqlDbType.NVarChar).Value = SearchTerm;
            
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

        public static bool IsClientExistByID(int ClientID)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Clients where ClientID = @clientID";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@ClientID", ClientID);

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

        public static bool IsClientExistByAccNum(string AccNum)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Clients where AccountNumber = @AccountNumber";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@AccountNumber", AccNum);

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

        public static bool IsClientExistByPincode(string pincode)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Clients where Pincode = @Pincode";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@Pincode", pincode);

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

        public static bool IsClientExistByName(string name)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Clients where Name = @Name";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@Name", name);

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

        public static bool IsClientExistByEmail(string email)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Clients where Email = @Email";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@Email", email);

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

        public static bool IsClientExistByPhone(string phone)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Clients where Phone = @Phone";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@Phone", phone);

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