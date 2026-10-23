using System;

namespace ModelProject
{
    public class LicenseModel
    {
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicenseClass { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public byte IssueReason { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsDetained { get; set; }

        public LicenseModel(int applicationID, int driverID, int licenseClass,
                      DateTime issueDate, DateTime expirationDate, string notes,
                      decimal paidFees, bool isActive, byte issueReason,
                      int createdByUserID , bool isDetained
)
        {
            LicenseID = 0; 
            ApplicationID = applicationID;
            DriverID = driverID;
            LicenseClass = licenseClass;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            Notes = notes;
            PaidFees = paidFees;
            IsActive = isActive;
            IssueReason = issueReason;
            CreatedByUserID = createdByUserID;
            IsDetained = isDetained;
        }

        public LicenseModel(int licensedID, int applicationID, int driverID, int licenseClass,
                      DateTime issueDate, DateTime expirationDate, string notes,
                      decimal paidFees, bool isActive, byte issueReason
                      , int createdByUserID , bool isDetained)
        {
            LicenseID = licensedID;
            ApplicationID = applicationID;
            DriverID = driverID;
            LicenseClass = licenseClass;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            Notes = notes;
            PaidFees = paidFees;
            IsActive = isActive;
            IssueReason = issueReason;
            CreatedByUserID = createdByUserID;
            IsDetained = isDetained;
        }

        public LicenseModel() { }
    }
}