using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ModelProject
{
    public class Person
    {
        public int PersonID { get; set;  }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public byte Gendor{ get; set; }
        public int NationalityCountryID { get; set; }

        public Person(int personID, string nationalNo, string firstName, string lastName,
              DateTime dateOfBirth, byte gender, int nationalityCountryID)
        {
            PersonID = personID;
            NationalNo = nationalNo;
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gendor = gender; 
            NationalityCountryID = nationalityCountryID;
        }

        public Person() { }
    }
}
