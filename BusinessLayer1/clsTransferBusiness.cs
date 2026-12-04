using DataAccessLayer1;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer1
{
    public class clsTransferBusiness
    {
        public enum enMode { AddNew = 1, Update = 2 }

        public enMode Mode = enMode.AddNew;

        public int TransID { get; set; }
        public DateTime Date_Time { get; set; }
        public string S_Account { get; set; }   //SourceAccountNumber
        public string D_Account { get; set; }   //DestinationAccountNumber
        public double Amount { get; set; }
        public double S_Balance { get; set; }      //SourceBalanceAfter
        public double D_Balance { get; set; }      //DestinationBalanceAfter
        public string Username { get; set; }


        public clsTransferBusiness()
        {
            this.TransID = -1;
            this.Date_Time = DateTime.Now;
            this.S_Account = "";
            this.D_Account = "";
            this.Amount = -1;
            this.S_Balance = -1;
            this.D_Balance = -1;
            this.Username = "";

            Mode = enMode.AddNew;
        }

        private clsTransferBusiness(int transID, DateTime date_time, string s_Account, string d_Account, double amount, double s_Balance, double d_Balance, string username)
        {
            this.TransID = transID;
            this.Date_Time = date_time;
            this.S_Account = s_Account;
            this.D_Account = d_Account;
            this.Amount = amount;
            this.S_Balance = s_Balance;
            this.D_Balance = d_Balance;
            this.Username = username;

            Mode = enMode.Update;
        }

        public static clsTransferBusiness FindByTransID(int transID)
        {
            DateTime Date_Time = DateTime.Now; string s_Account = ""; string d_Account = ""; double amount = -1; double s_Balance = -1; double d_Balance = -1; string username = "";

            if (clsTransferDataAccess.GetTransferByID(transID, ref Date_Time, ref s_Account, ref d_Account, ref amount, ref s_Balance, ref d_Balance, ref username))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsTransferBusiness(transID, Date_Time, s_Account, d_Account, amount, s_Balance, d_Balance, username);
            }
            else
            {
                return null;
            }
        }

        public static clsTransferBusiness FindByDateTime(DateTime Date_Time)
        {            
            int transID = -1; string s_Account = ""; string d_Account = ""; double amount = -1; double s_Balance = -1; double d_Balance = -1; string username = "";

            if (clsTransferDataAccess.GetTransferByDate(ref transID, Date_Time, ref s_Account, ref d_Account, ref amount, ref s_Balance, ref d_Balance, ref username))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsTransferBusiness(transID, Date_Time, s_Account, d_Account, amount, s_Balance, d_Balance, username);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewTransfer()
        {
            //call DataAccess Layer 
            this.TransID = clsTransferDataAccess.AddNewTransfer(this.Date_Time, this.S_Account, this.D_Account, this.Amount, this.S_Balance, this.D_Balance, this.Username);

            return (this.TransID != -1);
        }

        private bool _UpdateTransfer()
        {
            //call DataAccess Layer
            return clsTransferDataAccess.UpdateTransfer(this.TransID, this.Date_Time, this.S_Account, this.D_Account, this.Amount, this.S_Balance, this.D_Balance, this.Username);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewTransfer())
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
                    return _UpdateTransfer();
            }
            return false;
        }

        // أيضاً نستخدم للحذف دالة استاتيك على مستوى الكلاس وليس من خلال الاوبجكت
        // حيث من خلال الاوبجكت يتم حذف الأوبجكت ولكن تظل المعلومات في الميموري
        public static bool DeleteTransfer(int TransID)
        {
            return clsTransferDataAccess.DeleteTransferg(TransID);
        }

        public static DataTable GetAllTransfer()
        {
            return clsTransferDataAccess.GetAllTransfer();
        }

        public void Deposit(int amount) // إيداع
        {
            S_Balance += amount;
            Save();
        }

        public bool Withdraw(int amount)  // سحب
        {
            if (amount > S_Balance)
            {
                return false;
            }
            else
            {
                S_Balance -= amount;
                Save();
                return true;
            }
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
