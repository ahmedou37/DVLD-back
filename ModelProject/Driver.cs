using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ModelProject
{
    public class DriverModel
    {
        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }
        public int ActiveLicenses { get; set; }

        public DriverModel(int driverID, int personID, int createdByUserID, DateTime createdDate  , int activeLicenses)
        {
            DriverID = driverID;
            PersonID = personID;
            CreatedByUserID = createdByUserID;
            CreatedDate = createdDate;
            ActiveLicenses = activeLicenses;
        }

        public DriverModel() { }
    }
}