using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ModelProject
{
    public class licenseClass
    {

        public int LicenseClassID { get; set; }
        public string ClassName { get; set; }
        public string ClassDescription { get; set; }
        public int MinimumAllowedAge { get; set; }
        public int DefaultValidityLenght { get; set; }
        public decimal ClassFees { get; set; }

        public licenseClass() { }

        public licenseClass(int LicenseClassID, string ClassName, string ClassDescription,
                           int MinimumAllowedAge, int DefaultValidityLenght, decimal ClassFees)
        {
            this.LicenseClassID = LicenseClassID;
            this.ClassName = ClassName;
            this.ClassDescription = ClassDescription;
            this.MinimumAllowedAge = MinimumAllowedAge;
            this.DefaultValidityLenght = DefaultValidityLenght;
            this.ClassFees = ClassFees;
        }

    }
}

