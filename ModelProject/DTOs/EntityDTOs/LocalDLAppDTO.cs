using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelProject
{
    public class LocalDLAppDTO
    {
        public int LocalDrivingLicenseApplicationID { get; set; }
        public int LicenseClassID { get; set; }
        public int ApplicationID { get; set; }
        public int TestsPassed { get; set; }
        public int PersonID { get; set; }
        public string FullName { get; set; }
        public string NationalNo { get; set; }
        public DateTime ApplicationDate { get; set; }
        public byte ApplicationStatus { get; set; }



        public LocalDLAppDTO(int licenseClassID, int applicationID)
        {
            LocalDrivingLicenseApplicationID = 0;
            LicenseClassID = licenseClassID;
            ApplicationID = applicationID;
            TestsPassed = 0;
            PersonID = 0;
        }

        public LocalDLAppDTO(int localDrivingLicenseApplicationID, int licenseClassID,
                         int applicationID, int testsPassed, int personID, string fullName ,
                         string nationalNo, byte applicationStatus ,DateTime applicationDate )
        {
            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            LicenseClassID = licenseClassID;
            ApplicationID = applicationID;
            TestsPassed = testsPassed;
            PersonID = personID;
            FullName = fullName;
            NationalNo = nationalNo;
            ApplicationDate = applicationDate;
            ApplicationStatus = applicationStatus;

        }

        public LocalDLAppDTO() { }
    }
}
