using System;

namespace ModelProject
{
    public class DetainedLicenseDTO
    {
        public int DetainID { get; set; }
        public int LicenseID { get; set; }
        public DateTime DetainDate { get; set; }
        public decimal FineFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsReleased { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int? ReleasedByUserID { get; set; }
        public int? ReleaseApplicationID { get; set; }
        public string FullName { get; set; }
        public string NationalNo { get; set; }


        public DetainedLicenseDTO(int licenseID, DateTime detainDate, decimal fineFees,
                                    int createdByUserID, bool isReleased = false,
                                    DateTime? releaseDate = null, int? releasedByUserID = null,
                                    int? releaseApplicationID = null ,string fullName=null ,string nationalNo=null)
        {
            DetainID = 0;
            LicenseID = licenseID;
            DetainDate = detainDate;
            FineFees = fineFees;
            CreatedByUserID = createdByUserID;
            IsReleased = isReleased;
            ReleaseDate = releaseDate;
            ReleasedByUserID = releasedByUserID;
            ReleaseApplicationID = releaseApplicationID;
            FullName = fullName;
            NationalNo = nationalNo;
        }

        public DetainedLicenseDTO(int detainID, int licenseID, DateTime detainDate, decimal fineFees,
                                    int createdByUserID, bool isReleased, DateTime? releaseDate,
                                    int? releasedByUserID, int? releaseApplicationID, string fullName = null, string nationalNo = null)
        {
            DetainID = detainID;
            LicenseID = licenseID;
            DetainDate = detainDate;
            FineFees = fineFees;
            CreatedByUserID = createdByUserID;
            IsReleased = isReleased;
            ReleaseDate = releaseDate;
            ReleasedByUserID = releasedByUserID;
            ReleaseApplicationID = releaseApplicationID;
            FullName = fullName;
            NationalNo=nationalNo;
        }

        public DetainedLicenseDTO() { }
    }
}