using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer1
{
    public class clsEmployeesDataAccess
    {
        public static bool Employee(int EmpID, ref string Name, ref string Username, ref string Password, ref string Phone, ref string Email, ref string Address, ref string ImagePath, ref int Salary, ref int Permission)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Employees where EmpID = @EmpID";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@EmpID", EmpID);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;

                    EmpID = (int)Reader["EmpID"];
                    Name = (string)Reader["Name"];
                    Username = (string)Reader["Username"];
                    Password = (string)Reader["Password"];
                    Phone = (string)Reader["Phone"];
                    Email = (string)Reader["Email"];
                    Address = (string)Reader["Address"];
                    //ImagePath: allows null in database so we should handle null
                    if (Reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)Reader["ImagePath"];
                    }
                    else
                    {
                        ImagePath = string.Empty; // or ImagePath = "";
                    }
                    //Salary = (float)Reader["Salary"];
                    if (Reader["Salary"] != DBNull.Value)
                    {
                        Salary = Convert.ToInt32(Reader["Salary"]); // استخدام Convert لمنع الأخطاء
                    }
                    else
                    {
                        Salary = 0;
                    }

                    Permission = (int)Reader["Permission"];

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
                IsFound = false;
            }
            finally
            {
                Connect.Close();
            }
            return IsFound;
        }

        public static bool Employee(ref int EmpID, ref string Name, string Username, string Password, ref string Phone, ref string Email, ref string Address, ref string ImagePath,  ref int Salary, ref int Permission)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Employees where Username = @Username and Password = @password";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@Username", Username);
            Command.Parameters.AddWithValue("@Password", Password);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;

                    EmpID = (int)Reader["EmpID"];
                    Name = (string)Reader["Name"];
                    Username = (string)Reader["Username"];
                    Password = (string)Reader["Password"];
                    Phone = (string)Reader["Phone"];
                    Email = (string)Reader["Email"];
                    Address = (string)Reader["Address"];
                    //ImagePath: allows null in database so we should handle null
                    if (Reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)Reader["ImagePath"];
                    }
                    else
                    {
                        ImagePath = string.Empty; // or ImagePath = "";
                    }
                    //Salary = (float)Reader["Salary"];
                    if (Reader["Salary"] != DBNull.Value)
                    {
                        Salary = Convert.ToInt32(Reader["Salary"]); // استخدام Convert لمنع الأخطاء
                    }
                    else
                    {
                        Salary = 0;
                    }
                    Permission = (int)Reader["Permission"];

                    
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

        public static bool Employee(ref int EmpID, string Username, ref string Password, ref string Name, ref string Phone, ref string Email, ref string Address, ref string ImagePath, ref int Salary, ref int Permission)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);
            string Query = "select * from Employees where Username = @Username";
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@Username", Username);

            try
            {
                Connect.Open();
                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    // The record was found
                    IsFound = true;

                    EmpID = (int)Reader["EmpID"];
                    Name = (string)Reader["Name"];
                    Username = (string)Reader["Username"];
                    Password = (string)Reader["Password"];
                    Phone = (string)Reader["Phone"];
                    Email = (string)Reader["Email"];
                    Address = (string)Reader["Address"];
                    //ImagePath: allows null in database so we should handle null
                    if (Reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)Reader["ImagePath"];
                    }
                    else
                    {
                        ImagePath = string.Empty; // or ImagePath = "";
                    }
                    //Salary = (float)Reader["Salary"];
                    if (Reader["Salary"] != DBNull.Value)
                    {
                        Salary = Convert.ToInt32(Reader["Salary"]); // استخدام Convert لمنع الأخطاء
                    }
                    else
                    {
                        Salary = 0;
                    }
                    Permission = (int)Reader["Permission"];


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

        //CRUD
        //1- Create
        public static int AddNewEmployee(string Name, string Username, string Password, string Phone, string Email, string Address, string ImagePath, int Salary, int Permission)
        {
            //this function will return the new Client id if succeeded and -1 if not.
            int EmpID = -1;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = @"insert into Employees (Name, Username, Password, Phone, Email, Address, ImagePath, Salary, Permission)
                            Values (@Name, @Username, @Password, @Phone, @Email, @Address, @ImagePath, @Salary, @Permission);
                            select Scope_Identity();";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@Name", Name);
            Command.Parameters.AddWithValue("@Username", Username);
            Command.Parameters.AddWithValue("@Password", Password);
            Command.Parameters.AddWithValue("@Phone", Phone);
            Command.Parameters.AddWithValue("@Email", Email);
            Command.Parameters.AddWithValue("@Address", Address);
            if (ImagePath != "")
                Command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                Command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

            if (Salary != 0)
            {
                Command.Parameters.AddWithValue("@Salary", Salary);
            }
            else
            {
                Command.Parameters.AddWithValue("@Salary", DBNull.Value);
            }

            Command.Parameters.AddWithValue("@Permission", Permission);
                        
            try
            {
                Connect.Open();
                object Result = Command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    EmpID = insertedID;
                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine(ex.Message);
                EmpID = -1;
            }
            finally
            {
                Connect.Close();
            }
            return EmpID;
        }

        //2- Read
        public static DataTable GetAllEmployees()
        {
            DataTable dt = new DataTable();

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "SELECT * from Employees";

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

        public static DataTable GetLoginRegisters()
        {
            DataTable dt = new DataTable();

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "SELECT Date_Time, Username, Password, Permission from Employees";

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

        //3- Update
        public static bool UpdateEmployeeData(int EmpID, string Name, string Username, string Password, string Phone, string Email, string Address, string ImagePath, int Salary, int Permission)
        {
            int Result = 0;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = @"update Employees set
                            Name = @Name,
                            Username = @Username,
                            Password = @Password,
                            Phone = @Phone,
                            Email = @Email,
                            Address = @Address,
                            ImagePath = @ImagePath,
                            Salary = @Salary,
                            Permission = @Permission
                            where EmpID = @EmpID";
            
            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@EmpID", EmpID);
            Command.Parameters.AddWithValue("@Name", Name);
            Command.Parameters.AddWithValue("@Username", Username);
            Command.Parameters.AddWithValue("@Password", Password);
            Command.Parameters.AddWithValue("@Phone", Phone);
            Command.Parameters.AddWithValue("@Email", Email);
            Command.Parameters.AddWithValue("@Address", Address);
            if (ImagePath != "")
                Command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                Command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

            if (Salary != 0)
            {
                Command.Parameters.AddWithValue("@Salary", Salary);
            }
            else
            {
                Command.Parameters.AddWithValue("@Salary", DBNull.Value);
            }
            Command.Parameters.AddWithValue("@Permission", Permission );
                        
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

        //4- Delete
        public static bool DeleteEmployee(int EmpID)
        {
            int Result = 0;

            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "DELETE FROM Employees WHERE EmpID = @EmpID";

            //string Query = "DELETE FROM Employees " +
            //                "WHERE EmpID = @EmpID";

            //string Query = @"DELETE FROM Employees
            //                 WHERE EmpID = @EmpID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@EmpID", EmpID);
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

        public static bool DeleteEmployee(string username)
        {
            int Result = 0;

            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "DELETE FROM Employees WHERE Username = @Username";

            //string Query = "DELETE FROM Employees " +
            //                "WHERE EmpID = @EmpID";

            //string Query = @"DELETE FROM Employees
            //                 WHERE EmpID = @EmpID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@Username", username);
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

        public static bool IsEmployeeExist(int EmpID)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Employees where EmpID = @EmpID";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@EmpID", EmpID);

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

        public static bool IsEmployeeExistByUsername(string username)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Employees where Username = @Username";

            SqlCommand Command = new SqlCommand(Query, Connect);
            Command.Parameters.AddWithValue("@Username", username);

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
        
        public static bool IsEmployeeExistByPhone(string phone)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Employees where Phone = @Phone";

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

        public static bool IsEmployeeExistByEmail(string email)
        {
            bool IsFound = false;

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string Query = "select found = 1 from Employees where Email = @Email";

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

        public static DataTable GetEmployeeByUsername(string username)
        {
            DataTable dataTable = new DataTable();

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string query = @"SELECT * from Employees
                            WHERE Username LIKE '%' + @Username + '%'";

            SqlCommand Command = new SqlCommand(query, Connect);
            Command.Parameters.AddWithValue("@Username", username);

            try
            {
                Connect.Open();

                SqlDataReader Reader = Command.ExecuteReader();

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
                Connect.Close();
            }
            return dataTable;
        }

        public static DataTable GetEmployeeByName(string name)
        {
            DataTable dataTable = new DataTable();

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string query = @"SELECT * from Employees 
                            WHERE Name LIKE '%' + @Name + '%'";

            SqlCommand Command = new SqlCommand(query, Connect);
            Command.Parameters.AddWithValue("@Name", name);

            try
            {
                Connect.Open();

                SqlDataReader Reader = Command.ExecuteReader();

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
                Connect.Close();
            }
            return dataTable;
        }

        public static DataTable GetEmployeeByAddress(string address)
        {
            DataTable dataTable = new DataTable();

            SqlConnection Connect = new SqlConnection(clsConnectionSettings.ConnectionString);

            string query = @"SELECT * from Employees 
                            WHERE Address LIKE '%' + @Address + '%'";

            SqlCommand Command = new SqlCommand(query, Connect);
            Command.Parameters.AddWithValue("@Address", address);

            try
            {
                Connect.Open();

                SqlDataReader Reader = Command.ExecuteReader();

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
                Connect.Close();
            }
            return dataTable;
        }
    }
}
