using ModelProject;
using DataProject;
using System.Collections.Generic;
using System;
using System.Diagnostics;
using System.Configuration;


namespace BisnessLayerProject
{
    public class AppService
    {

        public static List<Application> FindAllApplications()
        {
            return AppRepo.FindAllApplications();
        }

        public static Application FindAppByID(int id)
        {
            return AppRepo.FindAppByID(id);
        }

        public static bool SetAppStatusToCancelled(int id)
        {
            if (id <= 0) { return false; }

            return AppRepo.SetAppStatusToCancelled(id);
        }

        public static List<LocalDLApp> FindAllLocalDLApps()
        {
            return AppRepo.FindAllLocalDLApps();
        }

        public static LocalDLApp FindLocalDLAppByID(int id)
        {
            return AppRepo.FindLocalDLAppByID(id);
        }

        public static int AddLocalDLApp(LocalDLApp app )
        {
            if ((!CheckLocalApp(app))|| app.PersonID <1) {  return 0; }
            if (!PersonRepo.IsPersonExiste(app.PersonID)) { return 0; }
            if (DoesPersoneAlreadyHadLDAppType(app.PersonID,app.LicenseClassID)) { return 0; }
            if (UserService.CurrentUser.UserId == 0)
            {
                Debug.WriteLine("no login user");
                return 0;
            }
                
            return AppRepo.AddLocalDLApp(app , UserService.CurrentUser.UserId);
        }

        public static bool DeleteLocalDLApp(int id)
        {
            if (id <= 0) { return false; }
            ;
            return AppRepo.DeleteLocalDLApp(id);
        }
        

        public static bool CheckLocalApp(LocalDLApp app)
        {
            Debug.WriteLine(app.LicenseClassID);
            Debug.WriteLine(app.TestsPassed);
            return !( app.LicenseClassID <= 0 || app.LicenseClassID > 7 ||app.TestsPassed <0 || app.TestsPassed > 3);
        }

        public static bool UpdateLocalDLApp(LocalDLApp app)
        {
            if(app.LocalDrivingLicenseApplicationID == 0) { return false;}
            if (!CheckLocalApp(app)) { return false; }
            return AppRepo.UpdateLocalDLApp(app);
        }

        public static bool increeseTestsPassed(int id)
        {
            if (id <= 0) { return false; };
            return AppRepo.increeseLocalDLAppTestsPassed(id);
        }


        public static List<LocalDLApp> FindByLicenseClassID(int licenseClassID)
        {
            return AppRepo.FindByLicenseClassID(licenseClassID);
        }


        public static bool IsLocalDLAppExiste(int id)
        {
            if (id <= 0) { return false; }
            ;
            return AppRepo.IsLocalDLAppExiste(id);
        }
       
        
        
        
        
        
        public static bool DoesPersoneAlreadyHadLDAppType(int personID , int licenseClassID )
        {
            return PersonRepo.DoesPersoneAlreadyHadLDAppTypeNotCancelled(personID, licenseClassID) ;
        }
        public static bool DoesPersonHasLicenseType(LocalDLApp app)
        {
            return PersonRepo.DoesPersonHasLicenseType(app.PersonID, (LicenseClass)app.LicenseClassID);
        }
        

    }
}