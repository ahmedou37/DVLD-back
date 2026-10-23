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
        public static int AddLicense(int localDLAppID, string Notes = null)
        {
            LocalDLApp app = AppService.FindLocalDLAppByID(localDLAppID);
            if(app.LocalDrivingLicenseApplicationID == 0) { return 0; }
            if (app.TestsPassed != 3) { return 0; }
            if (PersonRepo.DoesPersonHasLicenseType(app.PersonID, (LicenseClass)app.LicenseClassID)) { return 0; }
            if(UserService.CurrentUser.UserId==0)
            {
                Debug.WriteLine("no user login ");
                return 0;
            }
            return LicenseRepo.AddLocalLicense(app, UserService.CurrentUser.UserId, Notes);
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

        public static List<int> AddInternationalLicense(int licenseID)
        {
            LicenseModel license = FindLicenseByID(licenseID);
            if (license.LicenseID <= 0)
            {
                Debug.WriteLine("no license found");
                return new List<int> { 0, 0 };
            }
            int personID = LicenseRepo.getPersonIDByLicenseID(licenseID);
            if (personID == 0)
            {
                Debug.WriteLine("no person found for this license");
                return new List<int> { 0, 0 };
            }
            Debug.WriteLine("reached here 1 ");
            if ( !license.IsActive || license.ExpirationDate < DateTime.Now || license.LicenseClass != 3) { return new List<int> { 0, 0 }; }
            Debug.WriteLine("reached here 2 ");

            if (!LicenseRepo.IsLicenseExiste(license.LicenseID)) { return new List<int> { 0, 0 }; }
            Debug.WriteLine("reached here 3 ");

            if (PersonRepo.DoesPersonHasInternationalLicenseType(license.DriverID)) { return new List<int> { 0, 0 }; }
            Debug.WriteLine("reached here 4 ");


            return LicenseRepo.AddInternationalLicense(license ,personID, UserService.CurrentUser.UserId );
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
        public static List<int> RenewLicense(int licenseID , string Notes = null)
        {

            LicenseModel license = FindLicenseByID(licenseID);

            if (license.LicenseID==0)
            {
                Debug.WriteLine("no license found");
                return new List<int>() { 0, 0 };
            }

            if (license.IsActive == false || license.ExpirationDate > DateTime.Now) { return new List<int>() { 0,0}; }

            return LicenseRepo.RenewLicense(license, UserService.CurrentUser.UserId );
        }

        //replace for lost or damage
        public static List<int> ReplacementForDamageLicense(int licenseID, string Notes = null)
        {
            LicenseModel license = FindLicenseByID(licenseID);
            if (license.LicenseID == 0)
            {
                Debug.WriteLine("no license found");
                return new List<int>() { 0, 0 };
            }
            if (license.IsActive == false || license.ExpirationDate < DateTime.Now) { return new List<int>() { 0, 0 }; }
            Debug.WriteLine("reached !");
            return LicenseRepo.ReplacementForDamageLicense(license, UserService.CurrentUser.UserId);
        }

        public static List<int> ReplacementForLostLicense(int licenseID )
        {
            LicenseModel license = FindLicenseByID(licenseID);
            if (license.LicenseID == 0)
            {
                Debug.WriteLine("no license found");
                return new List<int>() { 0, 0 };
            }
            if (license.IsActive == false || license.ExpirationDate < DateTime.Now) { return new List<int>() { 0, 0 }; }

            return LicenseRepo.ReplacementForLostLicense(license, UserService.CurrentUser.UserId);
        }

        //detain and release
        public static int DetainLicense(int licenseID , decimal FineFeet)
        {
            LicenseModel license = FindLicenseByID(licenseID);
            if (license.LicenseID == 0)
            {
                Debug.WriteLine("no license found");
                return 0;
            }
            if (license.IsDetained == true) { return 0; }

            return LicenseRepo.DetainLicense(license, UserService.CurrentUser.UserId, FineFeet);
        }

        public static int ReleaseLicense(int licenseID )
        {
            LicenseModel license = FindLicenseByID(licenseID);
            if (license.LicenseID == 0)
            {
                Debug.WriteLine("no license found");
                return 0;
            }
            if (!license.IsDetained) { return 0; }
            int DetainID = LicenseRepo.GetDetainedLicenseID(license.LicenseID);
            if (DetainID==0)
            {
                Debug.WriteLine("no detainID found");
                return 0;
            }

            return LicenseRepo.ReleaseLicense(DetainID , license, UserService.CurrentUser.UserId);
        }

        public static List<DetainedLicenseModel> FindAllDetainedLicenses()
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
