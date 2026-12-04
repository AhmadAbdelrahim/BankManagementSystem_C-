using System;
using System.Data;
using DataAccessLayer1;

namespace BusinessLayer1
{
    public class clsPersonsBusiness 
    {

        public enum enMode { AddNew = 1, Update = 2 }
        public enMode Mode = enMode.AddNew;

        public int PersonID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public char Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        //public int CountryID { get; set; }
        //public string ImagePath { get; set; }

        public clsPersonsBusiness()
        {
            this.PersonID = -1;
            this.FirstName = "";
            this.LastName = "";
            this.Gender = ' ';
            this.DateOfBirth = DateTime.Now;
            this.Email = "";
            this.Phone = "";
            this.Address = "";
            //this.CountryID = -1;
            //this.ImagePath = "";
            Mode = enMode.AddNew;
        }

        private clsPersonsBusiness(int PersonID, string firstname, string lastname, char Gender, DateTime dateofbirth, string email, string phone, string address)
        {
            this.PersonID = PersonID;
            this.FirstName = firstname;
            this.LastName = lastname;
            this.Gender = Gender;
            this.DateOfBirth = dateofbirth;
            this.Email = email;
            this.Phone = phone;
            this.Address = address;
            //this.CountryID = countryid;
            //this.ImagePath = ImagePath;
            Mode = enMode.Update;
        }

        public static clsPersonsBusiness Find(int PersonID)
        {
            string FirstName = ""; string LastName = ""; char Gender = ' '; DateTime DateOfBirth = DateTime.Now; string Email = ""; string Phone = ""; string Address = "";

            if (clsPersonsDataAccess.Person(PersonID, ref FirstName, ref LastName, ref Gender, ref DateOfBirth, ref Email, ref Phone, ref Address))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsPersonsBusiness(PersonID, FirstName, LastName, Gender, DateOfBirth, Email, Phone, Address);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewPerson()
        {
            //call DataAccessLayer 
            this.PersonID = clsPersonsDataAccess.AddNewPerson(this.FirstName, this.LastName, this.Gender, this.DateOfBirth, this.Email, this.Phone, this.Address);

            return (this.PersonID != -1);
        }

        private bool _UpdatePersonData()
        {
            //call DataAccessLayer
            return clsPersonsDataAccess.UpdatePersonData(this.PersonID, this.FirstName, this.LastName, this.Gender, this.DateOfBirth, this.Email, this.Phone, this.Address);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewPerson())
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
                    return _UpdatePersonData();
            }
            return false;
        }

        // أيضاً نستخدم للحذف دالة استاتيك على مستوى الكلاس وليس من خلال الاوبجكت
        // حيث من خلال الاوبجكت يتم حذف الأوبجكت ولكن تظل المعلومات في الميموري
        public static bool DeletePerson(int PersonID)
        {
            return clsPersonsDataAccess.DeletePerson(PersonID);
        }

        public static DataTable GetAllPersons()
        {
            return clsPersonsDataAccess.GetAllPersons();
        }

        public static bool IsPersonExist(int PersonID)
        {
            return clsPersonsDataAccess.IsPersonExist(PersonID);
        }
    }
}