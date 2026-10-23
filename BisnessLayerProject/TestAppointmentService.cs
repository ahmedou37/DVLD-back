using ModelProject;
using DataProject;
using System.Collections.Generic;
using System;
using System.Diagnostics;

namespace BisnessLayerProject
{
    public class TestAppointmentService
    {
        public static List<TestAppointment> FindAllTestAppointments()
        {
            return TestAppointmentRepo.FindAllTestAppointments();
        }

        public static TestAppointment FindByID(int id)
        {
            return TestAppointmentRepo.FindByID(id);
        }


        public static int AddTestAppointment(TestAppointment appointment)
        {
            if (!CheckTestAppointment(appointment)) { return 0; }

            if (!AppRepo.IsLocalDLAppExiste(appointment.LocalDrivingLicenseApplicationID)) { return 0; }

            if (!IsTestAppointmentValid(appointment)) { return 0; }

            if (DoesLocalDlAppContainsAppointmentType(appointment)) { return 0; }

            appointment.CreatedByUserId =UserService.CurrentUser.UserId;
            TestType test= (TestType)appointment.TestTypeID;
            appointment.PaidFees = test.GetFees();//change this to db

            return TestAppointmentRepo.AddTestAppointment(appointment);
        }

        public static bool CheckTestAppointment(TestAppointment appointment)
        {
            return !(appointment.LocalDrivingLicenseApplicationID == 0 || appointment.TestTypeID <= 0 || appointment.TestTypeID > 3 );
        }

        public static bool UpdateTestAppointment(int id ,DateTime appointmentDate)
        {
            //if (!CheckTestAppointment(appointment)) { return false; }
            return TestAppointmentRepo.UpdateTestAppointment(id , appointmentDate);
        }

        public static bool DeleteTestAppointment(int id)
        {
            return TestAppointmentRepo.DeleteTestAppointment(id);
        }

        public static bool IsTestAppointmentValid(TestAppointment appointment)
        {
            return TestAppointmentRepo.IsTestAppointmentValid(appointment.TestTypeID , appointment.LocalDrivingLicenseApplicationID);
        }

        public static bool IsTestAppointmentExiste(int id)
        {
            return TestAppointmentRepo.IsTestAppointmentExiste(id);
        }


        public static List<TestAppointment> FindByLocalDrivingLicenseAppID(int localDrivingLicenseAppID)
        {
            return TestAppointmentRepo.FindByLocalDrivingLicenseAppID(localDrivingLicenseAppID);
        }
        public static List<TestAppointment> FindByLocalDLAppAndTestType(int localDrivingLicenseAppID, int testTypeID)
        {
            return TestAppointmentRepo.FindByLocalDLAppAndTestType(localDrivingLicenseAppID, testTypeID);
        }

        public static TestAppointment GetLastAppointmentByLocalLAppAndTest(int localDLAppID , int testTypeID)
        {
            return TestAppointmentRepo.GetLastAppointmentByLocalLAppAndTest(localDLAppID,testTypeID);
        }
        
        public static bool DoesLocalAppHasNonLockedAppointmentsOfTestType(int localDrivingLicenseAppID, int testTypeID)
        {
            return TestAppointmentRepo.DoesLocalAppHasNonLockedAppointmentsOfTestType(localDrivingLicenseAppID, testTypeID);
        }

        public static bool DoesItHasPassedTest(int localDrivingLicenseAppID, int testTypeID)
        {
            return TestAppointmentRepo.DoesLocalAppHasPassedTestOfTestType(localDrivingLicenseAppID, testTypeID);
        }

        public static int TakeTest(TestAppointment appointment , bool isPassed , string Note)
        {
            if (appointment.IsLocked == true) { return 0; };
            if (UserService.CurrentUser.UserId == 0)
            {
                Debug.WriteLine("no user lgin");
                return 0;
            }

            if (!TestAppointmentRepo.IsTestAppointmentExiste(appointment.TestAppointmentID)) { Debug.WriteLine("yeeeeeeeees"); return 0; }
            return TestAppointmentRepo.TakeTest(appointment, UserService.CurrentUser.UserId, isPassed , Note);
        }

        public static int RetakeTest(int TestAppointmentID, int PersonID , DateTime appointmentDate )
        {
            TestAppointment appointment = FindByID(TestAppointmentID);

            if (appointmentDate != null) { appointment.AppointmentDate = appointmentDate; }
            if (appointment.TestAppointmentID==0 || appointment.IsLocked == false) {  return 0; };

            if (UserService.CurrentUser.UserId == 0) { 
                Debug.WriteLine("no user lgin");
                return 0;
            }
           // if (!TestAppointmentRepo.IsTestAppointmentExiste(TestAppointmentID)) { return 0; }
            if (TestAppointmentRepo.DoesAppointmentHasPassedTests(TestAppointmentID)) { return 0; }

            return TestAppointmentRepo.RetakeTest(appointment,PersonID , UserService.CurrentUser.UserId);
        }
      
        public static bool DoesLocalDlAppContainsAppointmentType(TestAppointment appointment)
        {
            Debug.WriteLine("id : "+appointment.LocalDrivingLicenseApplicationID);
            foreach (TestAppointment test in  FindByLocalDrivingLicenseAppID(appointment.LocalDrivingLicenseApplicationID))
            {
                Debug.WriteLine(test.TestAppointmentID);
                if(test.TestTypeID==appointment.TestTypeID)
                {
                    return true;
                }
            }
            return false;
        }

        public static short CountLockedAppointments(int LocalDLAppID ,int testTypeID)
        {
            return TestAppointmentRepo.CountLockedAppointments(LocalDLAppID ,testTypeID);
        }
    }
}