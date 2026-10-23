using System;

namespace ModelProject
{
    public class InternationalLicenseModel
    {
        public int InternationalLicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public int CreatedByUserID { get; set; }

        public InternationalLicenseModel(int applicationID, int driverID, int issuedUsingLocalLicenseID,
                                         DateTime issueDate, DateTime expirationDate,
                                         bool isActive, int createdByUserID)
        {
            InternationalLicenseID = 0;
            ApplicationID = applicationID;
            DriverID = driverID;
            IssuedUsingLocalLicenseID = issuedUsingLocalLicenseID;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            IsActive = isActive;
            CreatedByUserID = createdByUserID;
        }

        public InternationalLicenseModel(int internationalLicenseID, int applicationID, int driverID,
                                         int issuedUsingLocalLicenseID, DateTime issueDate,
                                         DateTime expirationDate, bool isActive, int createdByUserID)
        {
            InternationalLicenseID = internationalLicenseID;
            ApplicationID = applicationID;
            DriverID = driverID;
            IssuedUsingLocalLicenseID = issuedUsingLocalLicenseID;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            IsActive = isActive;
            CreatedByUserID = createdByUserID;
        }

        public InternationalLicenseModel() { }
    }
}