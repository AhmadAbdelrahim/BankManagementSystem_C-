using DataAccessLayer1;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer1
{
    public class clsCurrenciesBusiness
    {
        public enum enMode { AddNew = 1, Update = 2 }
        public enMode Mode = enMode.AddNew;

        public int CurrencyID { get; set; }
        public string CountryName { get; set; }
        public string Code { get; set; }
        public string CurrencyName { get; set; }
        public double Rate { get; set; }

        public clsCurrenciesBusiness()
        {
            this.CurrencyID = -1;
            this.CountryName = "";
            this.Code = "";
            this.CurrencyName = "";
            this.Rate = 0;

            Mode = enMode.AddNew;
        }

        private clsCurrenciesBusiness(int CurrencyID, string CountryName, string Code, string CurrencyName, double Rate)
        {
            this.CurrencyID = CurrencyID;
            this.CountryName = CountryName;
            this.Code = Code;
            this.CurrencyName = CurrencyName;
            this.Rate = Rate;
            Mode = enMode.Update;
        }        

        public static clsCurrenciesBusiness FindByCurrencyID(int CurrencyID)
        {
            string CountryName = ""; string Code = ""; string CurrencyName = ""; double Rate = 0.0f;

            if (clsCurrenciesDataAccess.GetCurrencyByCurrencyID(CurrencyID, ref CountryName, ref Code, ref CurrencyName, ref Rate))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsCurrenciesBusiness(CurrencyID, CountryName, Code, CurrencyName, Rate);
            }
            else
            {
                return null;
            }
        }

        public static clsCurrenciesBusiness FindByCountryName(string CountryName)
        {
            int CurrencyID = -1; string Code = ""; string CurrencyName = ""; double Rate = 0.0f;

            if (clsCurrenciesDataAccess.GetCurrencyByCountryName(CountryName, ref CurrencyID, ref Code, ref CurrencyName, ref Rate))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsCurrenciesBusiness(CurrencyID, CountryName, Code, CurrencyName, Rate);
            }
            else
            {
                return null;
            }
        }

        public static clsCurrenciesBusiness FindByCode(string Code)
        {
            int CurrencyID = -1; string CountryName = ""; string CurrencyName = ""; double Rate = 0.0f;

            if (clsCurrenciesDataAccess.GetCurrencyByCode(Code, ref CurrencyID, ref CountryName, ref CurrencyName, ref Rate))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsCurrenciesBusiness(CurrencyID, CountryName, Code, CurrencyName, Rate);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewCurrency()
        {
            //call DataAccess Layer 
            this.CurrencyID = clsCurrenciesDataAccess.AddNewCurrency(this.CountryName, this.Code, this.CurrencyName, this.Rate);

            return (this.CurrencyID != -1);
        }

        private bool _UpdateCurrency()
        {
            //call DataAccess Layer
            return clsCurrenciesDataAccess.UpdateCurrency(this.CurrencyID, this.CountryName, this.Code, this.CurrencyName, this.Rate);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewCurrency())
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
                    return _UpdateCurrency();
            }
            return false;
        }

        // أيضاً نستخدم للحذف دالة استاتيك على مستوى الكلاس وليس من خلال الاوبجكت
        // حيث من خلال الاوبجكت يتم حذف الأوبجكت ولكن تظل المعلومات في الميموري
        public static bool DeleteCurremcy(int CurrencyID)
        {
            return clsCurrenciesDataAccess.DeleteCurrency(CurrencyID);
        }

        public static DataTable GetAllCurrencies()
        {
            return clsCurrenciesDataAccess.GetAllCurrencies();
        }

        public static DataTable FindCurrencyByCode(string code)
        {
            // استدعاء DAL للتحقق من وجود العميل
            return clsCurrenciesDataAccess.GetCurrencyByCode(code);
        }

        public static DataTable FindCurrencyByCountry(string countryname)
        {
            // استدعاء DAL للتحقق من وجود العميل
            return clsCurrenciesDataAccess.GetCurrencyByCountry(countryname);
        }

        public static bool IsCurrencyExist(int CurrencyID)
        {
            return clsCurrenciesDataAccess.IsCurrencyExist(CurrencyID);
        }

        public static bool IsCountryNameExist(string CountryName)
        {
            return clsCurrenciesDataAccess.IsCountryNameExist(CountryName);
        }

        public static bool IsCurrencyCodeExist(string code)
        {
            return clsCurrenciesDataAccess.IsCurrencyCodeExist(code);
        }
    }
}