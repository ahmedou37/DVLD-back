using DataProject;
using ModelProject;
using System.Collections.Generic;
using System.Diagnostics;

namespace BisnessLayerProject
{
    public class DriverService
    {
        public static List<DriverDTO> FindAllDrivers()
        {
            return DriverRepo.FindAllDrivers();
        }

        public static DriverModel FindDriverByID(int id)
        {
            return DriverRepo.FindDriverByID(id);
        }

        public static int AddDriver(int PersonID,int CreatedBy)
        {
            if (DriverRepo.isPersonAlreadyDriver(PersonID))
            {
                Debug.WriteLine("person already a driver ");
                return 0;
            }

            return DriverRepo.AddDriver(PersonID, CreatedBy);
        }

        public static int getDriverIDByPersonID(int PersonID)
        {
            return DriverRepo.getDriverIDByPersonID(PersonID);
        }
    }
}