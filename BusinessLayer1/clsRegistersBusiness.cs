using DataAccessLayer1;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace BusinessLayer1
{
    public class clsRegistersBusiness
    {
        public enum enMode { AddNew = 1, Update = 2 }
        public enMode Mode = enMode.AddNew;

        public enum enPermissions
        {
            eAll = -1, pClientList = 1, pAddNewClient = 2, pDeleteClient = 4,
            pUpdateClient = 8, pFindClient = 16, pTransactions = 32, pManageUsers = 64
        }

        public int RegID { get; set; }
        public DateTime Date_Time { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public enPermissions Permission { get; set; }

        public clsRegistersBusiness()
        {
            this.RegID = -1;
            this.Date_Time = DateTime.Now;
            this.Username = "";
            this.Password = "";         
            this.Permission = enPermissions.eAll;

            Mode = enMode.AddNew;
        }

        private clsRegistersBusiness(int RegID, DateTime Date_Time, string Username, string Password, enPermissions Permission)
        {
            this.RegID = RegID;
            this.Date_Time = Date_Time;
            this.Username = Username;
            this.Password = Password;          
            this.Permission = Permission;

            Mode = enMode.Update;
        }

        public static clsRegistersBusiness Find(int RegID)
        {
            DateTime Date_Time = DateTime.Now; string Username = ""; string Password = ""; int PermissionValue = -1;

            if (clsRegistersDataAccess.GetRegInfoByID(RegID, ref Date_Time, ref Username, ref Password, ref PermissionValue))
            {
                // هنا بنعمل كاستنج للـ PermissionValue إلى نوع الـ enum اللي عندنا
                enPermissions Permission = (enPermissions)PermissionValue;

                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsRegistersBusiness(RegID, Date_Time, Username, Password, Permission);
            }
            else
            {
                return null;
            }
        }

        /*
        public static clsRegistersBusiness Find(DateTime Date_Time)
        {
            int RegID = -1; int EmployeeID = -1;

            if (clsRegistersDataAccess.GetRegInfoByDate(Date_Time, ref RegID, ref EmployeeID))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsRegistersBusiness(RegID, Date_Time, EmployeeID);
            }
            else
            {
                return null;
            }
        }
        */

        private bool _AddNewReg()
        {
            //call DataAccess Layer 
            this.RegID = clsRegistersDataAccess.AddNewReg(this.Date_Time, this.Username, this.Password, (int)this.Permission);

            return (this.RegID != -1);
        }

        private bool _UpdateReg()
        {
            //call DataAccess Layer
            return clsRegistersDataAccess.UpdateReg(this.RegID, this.Date_Time, this.Username, this.Password, (int)this.Permission);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewReg())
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
                    return _UpdateReg();
            }
            return false;
        }

        // أيضاً نستخدم للحذف دالة استاتيك على مستوى الكلاس وليس من خلال الاوبجكت
        // حيث من خلال الاوبجكت يتم حذف الأوبجكت ولكن تظل المعلومات في الميموري
        public static bool DeleteReg(int RegID)
        {
            return clsRegistersDataAccess.DeleteReg(RegID);
        }

        public static DataTable GetAllRegisters()
        {
            return clsRegistersDataAccess.GetAllRegisters();
        }

        public static bool IsRegExist(int RegID)
        {
            return clsRegistersDataAccess.IsRegExist(RegID);
        }

        public static bool IsRegExist(DateTime Date_Time)
        {
            return clsRegistersDataAccess.IsRegExist(Date_Time);
        }
    }
}
