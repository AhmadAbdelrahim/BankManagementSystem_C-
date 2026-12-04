using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;

namespace BusinessLayer1
{
    public static class clsPermissionHelper
    {
        public static bool CheckPermission(clsEmployeesBusiness employee, clsEmployeesBusiness.enPermissions permission)
        {
            if (employee == null)
                return false;

            return employee.CheckAccessPermission(permission);
        }

        public static void ShowAccessDeniedMessage()
        {            
            MessageBox.Show("Access Denied\nYou don't have permission to do this.\nPlease contact your admin.",
                           "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
    }
}
