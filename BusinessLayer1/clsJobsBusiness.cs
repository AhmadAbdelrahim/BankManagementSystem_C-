using DataAccessLayer1;
using System;
using System.Data;


namespace BusinessLayer1
{
    public class clsJobsBusiness
    {
        public enum enMode { AddNew = 1, Update = 2 }
        public enMode Mode = enMode.AddNew;

        public int JobID { get; set; }
        public string JobName { get; set; }
        public int DepID { get; set; }

        public clsJobsBusiness()
        {
            this.JobID = -1;
            this.JobName = "";
            this.DepID = -1;

            Mode = enMode.AddNew;
        }

        private clsJobsBusiness(int JobID, string JobName, int DepID)
        {
            this.JobID = JobID;
            this.JobName = JobName;
            this.DepID = DepID;

            Mode = enMode.Update;
        }

        public static clsJobsBusiness Find(int JobID)
        {
            string JobName = ""; int DepID = -1;

            if (clsJobsDataAccess.GetJobInfoByID(JobID, ref JobName, ref DepID))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsJobsBusiness(JobID, JobName, DepID);
            }
            else
            {
                return null;
            }
        }

        public static clsJobsBusiness Find(string JobName)
        {
            int JobID = -1; int DepID = -1;

            if (clsJobsDataAccess.GetJobInfoByName(JobName, ref JobID, ref DepID))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsJobsBusiness(JobID, JobName, DepID);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewJob()
        {
            //call DataAccess Layer 
            this.JobID = clsJobsDataAccess.AddNewJob(this.JobName, this.DepID);

            return (this.JobID != -1);
        }

        private bool _UpdateJob()
        {
            //call DataAccess Layer
            return clsJobsDataAccess.UpdateJob(this.JobID, this.JobName, this.DepID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewJob())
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
                    return _UpdateJob();
            }
            return false;
        }

        // أيضاً نستخدم للحذف دالة استاتيك على مستوى الكلاس وليس من خلال الاوبجكت
        // حيث من خلال الاوبجكت يتم حذف الأوبجكت ولكن تظل المعلومات في الميموري
        public static bool DeleteJob(int JobID)
        {
            return clsJobsDataAccess.DeleteJob(JobID);
        }

        public static DataTable GetAllJobs()
        {
            return clsJobsDataAccess.GetAllJobs();
        }

        public static bool IsJobExist(int JobID)
        {
            return clsJobsDataAccess.IsJobExist(JobID);
        }

        public static bool IsJobExist(string JobName)
        {
            return clsJobsDataAccess.IsJobExist(JobName);
        }
    }
}
