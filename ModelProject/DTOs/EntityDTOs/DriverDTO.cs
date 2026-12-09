using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ModelProject
{
    public class DriverDTO
    {
        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }
        public int ActiveLicenses { get; set; }
        public string FullName { get; set; }
        public string NationalNo { get; set; }

        public DriverDTO(int driverID, int personID, int createdByUserID, DateTime createdDate, int activeLicenses
                        , string fullName = null, string nationalNo = null)
        {
            DriverID = driverID;
            PersonID = personID;
            CreatedByUserID = createdByUserID;
            CreatedDate = createdDate;
            ActiveLicenses = activeLicenses;
            FullName = fullName;
            NationalNo = nationalNo;
        }

        public DriverDTO() { }
    }
}