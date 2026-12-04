using DataAccessLayer1;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer1
{
    public static class Session
    {
        public static string Username { get; set; }
    } 

    public class clsEmployeesBusiness
    {
        public enum enMode { AddNew = 1, Update = 2 }
        public enMode Mode = enMode.AddNew;

        public enum enPermissions
        {
            eAll = -1, pClientList = 1, pAddNewClient = 2, pDeleteClient = 4,
            pUpdateClient = 8, pFindClient = 16, pTransactions = 32, pManageUsers = 64, pLoginRegisters = 128, pCurrencies = 256
        }
        
        public int EmpID { get; set; }
        public string Name { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string ImagePath { get; set; }
        public int Salary { get; set; }        
        public enPermissions Permission { get; set; }

        public clsEmployeesBusiness()
        {
            this.EmpID = -1;
            this.Name = "";
            this.Username = "";
            this.Password = "";
            this.Phone = "";
            this.Email = "";
            this.Address = "";
            this.ImagePath = "";
            this.Salary = -1;
            this.Permission = enPermissions.eAll;

            Mode = enMode.AddNew;
        }

        private clsEmployeesBusiness(int EmpID, string Name, string Username, string Password, string Phone, string Email, string Address, string ImagePath, int Salary, enPermissions Permission)
        {
            this.EmpID = EmpID;
            this.Name = Name;
            this.Username = Username;
            this.Password = Password;
            this.Phone = Phone;
            this.Email = Email;
            this.Address = Address;
            this.ImagePath = ImagePath;
            this.Salary = Salary;
            this.Permission = Permission;

            Mode = enMode.Update;
        }

        public static clsEmployeesBusiness Find(int EmpID)
        {
            string Name = ""; string Username = ""; string Password = ""; string Phone = ""; string Email = ""; string Address = ""; string ImagePath = ""; int Salary = -1; int PermissionValue = -1;

            if (clsEmployeesDataAccess.Employee(EmpID, ref Name, ref Username, ref Password, ref Phone, ref Email, ref Address, ref ImagePath, ref Salary, ref PermissionValue))
            {
                // هنا بنعمل كاستنج للـ PermissionValue إلى نوع الـ enum اللي عندنا
                enPermissions Permission = (enPermissions)PermissionValue;

                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsEmployeesBusiness(EmpID, Name, Username, Password, Phone, Email, Address, ImagePath, Salary, Permission);
            }
            else
            {
                return null;
            }
        }

        public static clsEmployeesBusiness Find(string Username, string Password)
        {
            int EmpID = -1;  string Name = ""; string Phone = ""; string Email = ""; string Address = ""; string ImagePath = ""; int Salary = -1; int PermissionValue = -1;

            if (clsEmployeesDataAccess.Employee(ref EmpID, ref Name, Username, Password, ref Phone, ref Email, ref Address, ref ImagePath, ref Salary, ref PermissionValue))
            {
                // هنا بنعمل كاستنج للـ PermissionValue إلى نوع الـ enum اللي عندنا
                enPermissions Permission = (enPermissions)PermissionValue;

                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsEmployeesBusiness(EmpID, Name, Username, Password, Phone, Email, Address, ImagePath, Salary, Permission);
            }
            else
            {
                return null;
            }
        }

        public static clsEmployeesBusiness FindByUsername(string Username)
        {
            int EmpID = -1; string Password = ""; string Name = ""; string Phone = ""; string Email = ""; string Address = ""; string ImagePath = ""; int Salary = -1; int PermissionValue = -1;

            if (clsEmployeesDataAccess.Employee(ref EmpID, Username, ref Password, ref Name, ref Phone, ref Email, ref Address, ref ImagePath, ref Salary, ref PermissionValue))
            {
                // هنا بنعمل كاستنج للـ PermissionValue إلى نوع الـ enum اللي عندنا
                enPermissions Permission = (enPermissions)PermissionValue;

                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsEmployeesBusiness(EmpID, Name, Username, Password, Phone, Email, Address, ImagePath, Salary, Permission);
            }
            else
            {
                return null;
            }
        }


        public static DataTable FindEmployeeByUsername(string username)
        {
            // استدعاء DAL للتحقق من وجود الموظف
            return clsEmployeesDataAccess.GetEmployeeByUsername(username);
        }

        public static DataTable FindEmployeeByName(string name)
        {
            // استدعاء DAL للتحقق من وجود العميل
            return clsEmployeesDataAccess.GetEmployeeByName(name);
        }

        public static DataTable FindEmployeeByAddress(string address)
        {
            // استدعاء DAL للتحقق من وجود العميل
            return clsEmployeesDataAccess.GetEmployeeByAddress(address);
        }

        private bool _AddNewEmployee()
        {
            //call DataAccessLayer 
            this.EmpID = clsEmployeesDataAccess.AddNewEmployee(this.Name, this.Username, this.Password, this.Phone, this.Email, this.Address, this.ImagePath, this.Salary, (int)this.Permission);

            return (this.EmpID != -1);
        }

        private bool _UpdateEmployeeData()
        {
            //call DataAccessLayer
            return clsEmployeesDataAccess.UpdateEmployeeData(this.EmpID, this.Name, this.Username, this.Password, this.Phone, this.Email, this.Address, this.ImagePath, this.Salary, (int)this.Permission);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewEmployee())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                case enMode.Update:
                    return _UpdateEmployeeData();
            }
            return false;
        }

        // أيضاً نستخدم للحذف دالة استاتيك على مستوى الكلاس وليس من خلال الاوبجكت
        // حيث من خلال الاوبجكت يتم حذف الأوبجكت ولكن تظل المعلومات في الميموري
        public static bool DeleteEmployee(int EmpID)
        {
            return clsEmployeesDataAccess.DeleteEmployee(EmpID);
        }

        public static bool DeleteEmployee(string username)
        {
            return clsEmployeesDataAccess.DeleteEmployee(username);
        }

        public static DataTable GetAllEmployees()
        {
            return clsEmployeesDataAccess.GetAllEmployees();
        }

        public static bool IsEmployeeExist(int EmpID)
        {
            return clsEmployeesDataAccess.IsEmployeeExist(EmpID);
        }

        public static bool IsEmployeeExistByUsername(string username)
        {
            return clsEmployeesDataAccess.IsEmployeeExistByUsername(username);
        }

        public static bool IsEmployeeExistByPhone(string phone)
        {
            return clsEmployeesDataAccess.IsEmployeeExistByPhone(phone);
        }

        public static bool IsEmployeeExistByEmail(string email)
        {
            return clsEmployeesDataAccess.IsEmployeeExistByEmail(email);
        }

        public bool IsEmpty()
        {
            return string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password);
        }

        public bool CheckAccessPermission(enPermissions Permission)
        {
            if (this.Permission == enPermissions.eAll)
                return true;

            if ((Permission & this.Permission) == Permission)
                return true;

            else
                return false;
        }

     
    }
}
