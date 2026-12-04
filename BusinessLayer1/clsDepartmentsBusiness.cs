using System;
using System.Data;
using DataAccessLayer1;

namespace BusinessLayer1
{
    public class clsDepartmentsBusiness
    {

        public enum enMode { AddNew = 1, Update = 2 }
        public enMode Mode = enMode.AddNew;

        public int DepID { get; set; }
        public string DepartName { get; set; }
        
        public clsDepartmentsBusiness()
        {
            this.DepID = -1;
            this.DepartName = "";
            
            Mode = enMode.AddNew;
        }

        private clsDepartmentsBusiness(int DepID, string DepartName)
        {
            this.DepID = DepID;
            this.DepartName = DepartName;
            
            Mode = enMode.Update;
        }

        public static clsDepartmentsBusiness Find(int DepID)
        {
            string DepartName = "";

            if (clsDepartmentsDataAccess.GetDepartmentInfoByID(DepID, ref DepartName))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsDepartmentsBusiness(DepID, DepartName);
            }
            else
            {
                return null;
            }
        }

        public static clsDepartmentsBusiness Find(string DepartName)
        {
            int DepID = -1;

            if (clsDepartmentsDataAccess.GetDepartmentInfoByName(DepartName, ref DepID))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsDepartmentsBusiness(DepID, DepartName);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewDepartment()
        {
            //call DataAccess Layer 
            this.DepID = clsDepartmentsDataAccess.AddNewDepartment(this.DepartName);

            return (this.DepID != -1);
        }

        private bool _UpdateDepartment()
        {
            //call DataAccess Layer
            return clsDepartmentsDataAccess.UpdateDepartment(this.DepID, this.DepartName);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewDepartment())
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
                    return _UpdateDepartment();
            }
            return false;
        }

        // أيضاً نستخدم للحذف دالة استاتيك على مستوى الكلاس وليس من خلال الاوبجكت
        // حيث من خلال الاوبجكت يتم حذف الأوبجكت ولكن تظل المعلومات في الميموري
        public static bool DeleteDepartment(int ID)
        {
            return clsDepartmentsDataAccess.DeleteDepartment(ID);
        }

        public static DataTable GetAllDepartments()
        {
            return clsDepartmentsDataAccess.GetAllDepartments();
        }

        public static bool IsDepartmentExist(int DepID)
        {
            return clsDepartmentsDataAccess.IsDepartmentExist(DepID);
        }

        public static bool IsDepartmentExist(string DepartmentName)
        {
            return clsDepartmentsDataAccess.IsDepartmentExist(DepartmentName);
        }
    }
}