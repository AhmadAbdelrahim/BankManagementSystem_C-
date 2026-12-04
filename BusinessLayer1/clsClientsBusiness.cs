using DataAccessLayer1;
using System;
using System.Data;
using System.Net;
using System.Security.Policy;
using System.Windows.Forms;

namespace BusinessLayer1
{
    public class clsClientsBusiness
    {

        public enum enMode { AddNew = 1, Update = 2 }
        public enMode Mode = enMode.AddNew;

        public int ClientID { get; set; }
        public string AccountNumber { get; set; }
        public string Pincode { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public double Balance { get; set; }
        public string ImagePath { get; set; }
   
        public clsClientsBusiness()
        {
            this.ClientID = -1;
            this.AccountNumber = "";
            this.Pincode = "";
            this.Name = "";
            this.Email = "";
            this.Phone = "";
            this.Balance = 0.0;
            this.ImagePath = "";

            Mode = enMode.AddNew;
        }

        private clsClientsBusiness(int ClientID, string AccountNumber, string Pincode, string Name, string Email, string Phone, double Balance, string ImagePath)
        {
            this.ClientID = ClientID;
            this.AccountNumber = AccountNumber;
            this.Pincode = Pincode;
            this.Name = Name;
            this.Email = Email;
            this.Phone = Phone;
            this.Balance = Balance;
            this.ImagePath = ImagePath;

            Mode = enMode.Update;
        }

        public static clsClientsBusiness Find(int ClientID)
        {
            string AccountNumber = ""; string Pincode = ""; string Name = ""; string Email = "";  string Phone = ""; double Balance = 0.0; string ImagePath = "";

            if (clsClientsDataAccess.Client(ClientID, ref AccountNumber, ref Pincode, ref Name, ref Email, ref Phone, ref Balance, ref ImagePath))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsClientsBusiness(ClientID, AccountNumber, Pincode, Name, Email, Phone, Balance, ImagePath);
            }
            else
            {
                return null;
            }
        }

        public static clsClientsBusiness FindByAccountNumber(string AccNum)
        {
            int ClientID = -1; string Pincode = ""; string Name = ""; string Email = ""; string Phone = ""; double Balance = 0.0; string ImagePath = "";

            if (clsClientsDataAccess.ClientByAccountNumber(ref ClientID, AccNum, ref Pincode, ref Name, ref Email, ref Phone, ref Balance, ref ImagePath))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsClientsBusiness(ClientID, AccNum, Pincode, Name, Email, Phone, Balance, ImagePath);
            }
            else
            {
                return null;
            }
        }

        public static clsClientsBusiness FindByName(string name)
        {
            int ClientID = -1; string AccNum = ""; string Pincode = "";  string Email = ""; string Phone = ""; double Balance = 0.0; string ImagePath = "";

            if (clsClientsDataAccess.ClientByName(ref ClientID, ref AccNum, ref Pincode, name, ref Email, ref Phone, ref Balance, ref ImagePath))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsClientsBusiness(ClientID, AccNum, Pincode, name, Email, Phone, Balance, ImagePath);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewClient()
        {           
            //call DataAccessLayer 
            this.ClientID = clsClientsDataAccess.AddNewClient(this.AccountNumber, this.Pincode, this.Name, this.Email, this.Phone, this.Balance, this.ImagePath);

            return (this.ClientID != -1);
        }

        private bool _UpdateClientData()
        {
            //call DataAccessLayer
            return clsClientsDataAccess.UpdateClientData(this.ClientID, this.AccountNumber, this.Pincode, this.Name, this.Email, this.Phone, this.Balance, this.ImagePath);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewClient())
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
                    return _UpdateClientData();
            }
            return false;
        }

        // أيضاً نستخدم للحذف دالة استاتيك على مستوى الكلاس وليس من خلال الاوبجكت
        // حيث من خلال الاوبجكت يتم حذف الأوبجكت ولكن تظل المعلومات في الميموري
        public static bool DeleteClient(int ClientID)
        {
            return clsClientsDataAccess.DeleteClient(ClientID);
        }

        public static bool DeleteClient(string AccNum)
        {
            return clsClientsDataAccess.DeleteClient(AccNum);
        }

        public static DataTable GetAllClients()
        {
            return clsClientsDataAccess.GetAllClients();
        }

        public static DataTable FindClientByAccountNumber(string AccNum)
        {            
            // استدعاء DAL للتحقق من وجود العميل
            return clsClientsDataAccess.GetClientByAccountNumber(AccNum);
        }

        public static DataTable FindClientByName(string name)
        {
            // استدعاء DAL للتحقق من وجود العميل
            return clsClientsDataAccess.GetClientByName(name);
        }

        public static DataTable FindClientByBalance(string balance)
        {
            // استدعاء DAL للتحقق من وجود العميل
            return clsClientsDataAccess.GetClientByBalance(balance);
        }

        public static bool IsClientExistByID(int ClientID)
        {
            return clsClientsDataAccess.IsClientExistByID(ClientID);
        }

        public static bool IsClientExistByAccNum(string AccNum)
        {
            return clsClientsDataAccess.IsClientExistByAccNum(AccNum);
        }

        public static bool IsClientExistByPincode(string pincode)
        {
            return clsClientsDataAccess.IsClientExistByPincode(pincode);
        }

        public static bool IsClientExistByName(string name)
        {
            return clsClientsDataAccess.IsClientExistByName(name);
        }

        public static bool IsClientExistByEmail(string email)
        {
            return clsClientsDataAccess.IsClientExistByEmail(email);
        }

        public static bool IsClientExistByPhone(string phone)
        {
            return clsClientsDataAccess.IsClientExistByPhone(phone);
        }

        public void Deposit(double amount) // إيداع
        {
            Balance += amount;
            Save();
        }

        public bool Withdraw(double amount)  // سحب
        {
            if (amount > Balance)
            {
                return false;
            }
            else
            {
                Balance -= amount;
                Save();
                return true;
            }
        }
    }
}