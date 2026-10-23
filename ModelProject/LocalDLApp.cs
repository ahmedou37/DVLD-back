using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelProject
{
    public class LocalDLApp
    {
        public int LocalDrivingLicenseApplicationID { get; set; }
        public int LicenseClassID { get; set; }
        public int ApplicationID { get; set; }
        public int TestsPassed { get; set; }
        public int PersonID { get; set; }

        public LocalDLApp(int licenseClassID, int applicationID)
        {
            LocalDrivingLicenseApplicationID = 0;
            LicenseClassID = licenseClassID;
            ApplicationID = applicationID;
            TestsPassed = 0;
            PersonID = 0;
        }

        public LocalDLApp(int localDrivingLicenseApplicationID, int licenseClassID,
                         int applicationID, int testsPassed , int personID)
        {
            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            LicenseClassID = licenseClassID;
            ApplicationID = applicationID;
            TestsPassed = testsPassed;
            PersonID = personID;
        }

        public LocalDLApp(){}
    }
}
 