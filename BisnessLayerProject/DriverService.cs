using DataProject;
using ModelProject;
using System.Collections.Generic;
using System.Diagnostics;

namespace BisnessLayerProject
{
    public class DriverService
    {
        public static List<DriverModel> FindAllDrivers()
        {
            return DriverRepo.FindAllDrivers();
        }

        public static DriverModel FindDriverByID(int id)
        {
            return DriverRepo.FindDriverByID(id);
        }

        public static int AddDriver(int PersonID)
        {
            if (DriverRepo.isPersonAlreadyDriver(PersonID))
            {
                Debug.WriteLine("person already a driver ");
                return 0;
            }

            return DriverRepo.AddDriver(PersonID, UserService.CurrentUser.UserId);
        }

        public static int getDriverIDByPersonID(int PersonID)
        {
            return DriverRepo.getDriverIDByPersonID(PersonID);
        }
    }
}