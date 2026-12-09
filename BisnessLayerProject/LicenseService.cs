using DataProject;
using ModelProject;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BisnessLayerProject
{
    public class LicenseService
    {
        public static int AddLicense(int localDLAppID,int userID, string Notes = null)
        {
            LocalDLApp app = AppService.FindLocalDLAppByID(localDLAppID);
            if(app.LocalDrivingLicenseApplicationID == 0) { return 0; }
            if (app.TestsPassed != 3) { return 0; }
            //if (PersonRepo.DoesPersonHasLicenseType(app.PersonID, app.LicenseClassID)) { return 0; }
          
            return LicenseRepo.AddLocalLicense(app, userID, Notes);
        }

        public static LicenseModel FindLicenseByID(int licenseID)
        {
            return  LicenseRepo.FindLicenseByID(licenseID);
        }



        public static LicenseModel FindLicenseByAppID(int appID)
        {
            return LicenseRepo.FindLicenseByAppID(appID);
        }
        public static LicenseModel FindLicenseByLocalDLAppID(int appID)
        {
            return LicenseRepo.FindLicenseByLocalDLAppID(appID);
        }

        public static List<LicenseModel> FindLicensesByPersonID(int personID)
        {
            return LicenseRepo.FindLicensesByPersonID(personID);
        }

        public static bool IsLicenseExpired(int licenseID)
        {
            return LicenseRepo.IsLicenseExpired(licenseID);
        }


        //international
        public static List<InternationalLicenseModel> FindAllInternationalLicenses()
        {
            return LicenseRepo.FindAllInternationalLicenses();
        }

        public static List<int> AddInternationalLicense(int licenseID ,int userID)
        {
            LicenseModel license = FindLicenseByID(licenseID);
            if (license.LicenseID <= 0)
            {
                Debug.WriteLine("no license found");
                return new List<int> { 0, 0 };
            }
            if ( !license.IsActive || license.ExpirationDate < DateTime.Now || license.LicenseClass != 3 || license.IsDetained) { return new List<int> { 0, 0 }; }
         
            int personID = LicenseRepo.getPersonIDByLicenseID(licenseID);
            if (personID == 0)
            {
                Debug.WriteLine("no person found for this license");
                return new List<int> { 0, 0 };
            }

            if (DriverRepo.DoesDriverHasInternationalLicense(license.DriverID)) { return new List<int> { 0, 0 }; }

            return LicenseRepo.AddInternationalLicense(license ,personID, userID );
        }
        public static InternationalLicenseModel FindInternationalLicenseByID(int intAppID)
        {
            return LicenseRepo.FindInternationalLicenseByID(intAppID);
        }
        
        public static InternationalLicenseModel FindInternationalLicenseByAppID(int appID)
        {
            return LicenseRepo.FindInternationalLicenseByAppID(appID);
        }

        public static List<InternationalLicenseModel> FindInternationalLicensesByPersonID(int personID)
        {
            return LicenseRepo.FindInternationalLicensesByPersonID(personID);
        }

        public static bool doesPersonHasActiveIntLicense(int personID)
        {
            return LicenseRepo.doesPersonHasActiveIntLicense(personID);
        }

        public static decimal GetLicenseClassFees(int licenseClassID)
        {
            return LicenseRepo.GetLicenseClassFees(licenseClassID);
        }

        //renew license
        public static List<int> RenewLicense(int licenseID, int userID , string Notes = null)
        {

            LicenseModel license = FindLicenseByID(licenseID);

            if (license.LicenseID==0)
            {
                Debug.WriteLine("no license found");
                return new List<int>() { 0, 0 };
            }

            if (license.IsActive == false || license.ExpirationDate > DateTime.Now || license.IsDetained) { return new List<int>() { 0,0}; }

            return LicenseRepo.RenewLicense(license, userID );
        }

        //replace for lost or damage
        public static List<int> ReplacementForDamageLicense(int licenseID, int userID , string Notes = null)
        {
            LicenseModel license = FindLicenseByID(licenseID);
            if (license.LicenseID == 0)
            {
                Debug.WriteLine("no license found");
                return new List<int>() { 0, 0 };
            }
            if (license.IsActive == false || license.ExpirationDate < DateTime.Now || license.IsDetained) { return new List<int>() { 0, 0 }; }

            return LicenseRepo.ReplacementForDamageLicense(license, userID);
        }

        public static List<int> ReplacementForLostLicense(int licenseID, int userID)
        {
            LicenseModel license = FindLicenseByID(licenseID);
            if (license.LicenseID == 0)
            {
                Debug.WriteLine("no license found");
                return new List<int>() { 0, 0 };
            }
            if (license.IsActive == false || license.ExpirationDate < DateTime.Now ||license.IsDetained) { return new List<int>() { 0, 0 }; }

            return LicenseRepo.ReplacementForLostLicense(license, userID);
        }

        //detain and release
        public static int DetainLicense(int licenseID, int userID, decimal FineFeet)
        {
            LicenseModel license = FindLicenseByID(licenseID);
            if (license.LicenseID == 0)
            {
                Debug.WriteLine("no license found");
                return 0;
            }
            if (license.IsDetained || !license.IsActive) { return 0; }

            return LicenseRepo.DetainLicense(licenseID, userID, FineFeet);
        }

        public static int ReleaseLicense(int detainID, int userID)
        {
            int licenseID = LicenseRepo.GetLicenseIDByDetainedID(detainID);

            Debug.WriteLine("license ID : " + licenseID);

            LicenseModel license = FindLicenseByID(licenseID);
            if (license.LicenseID == 0)
            {
                Debug.WriteLine("no license found");
                return 0;
            }
            if (!license.IsDetained) { return 0; }

            return LicenseRepo.ReleaseLicense(detainID,licenseID, userID);
        }

        public static List<DetainedLicenseDTO> FindAllDetainedLicenses()
        {

            return LicenseRepo.FindAllDetainedLicenses();
        }
        public static DetainedLicenseModel FindDetainedLicenseByID(int detainID)
        {

            return LicenseRepo.FindDetainedLicenseByID(detainID);
        }
        public static DetainedLicenseModel FindDetainedLicenseByLicenseID(int licenseID)
        {

            return LicenseRepo.FindDetainedLicenseByLicenseID(licenseID);
        }

        //license classes
        public static List<licenseClass> getAllLicenseClasses()
        {

            return LicenseRepo.getAllLicenseClasses();
        }
        public static licenseClass getLicenseClasseByID(int licenseID)
        {

            return LicenseRepo.getLicenseClasseByID(licenseID);
        }

        public static int getPersonIDByLicenseID(int licenseID)
        {

            return LicenseRepo.getPersonIDByLicenseID(licenseID);
        }


    }
}
