using System;

namespace ModelProject
{
    public class TestAppointment
    {
        public int TestAppointmentID { get; set; }
        public int TestTypeID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserId { get; set; }
        public bool IsLocked { get; set; } = false;
        public int RetakeTestApplicationID { get; set; } = 0;

        public TestAppointment()
        {
            TestAppointmentID = 0;
            TestTypeID = 0;
            LocalDrivingLicenseApplicationID = 0;
            AppointmentDate = DateTime.Now;
            PaidFees = 0;
            CreatedByUserId = 0;
            IsLocked = false;
            RetakeTestApplicationID = 0;
        }

        public TestAppointment(int testAppointmentID, int testTypeID, int localDrivingLicenseAppID,
            DateTime appointmentDate, decimal paidFees, int createdByUserId, bool isLocked, int retakeTestApplicationID)
        {
            TestAppointmentID = testAppointmentID;
            TestTypeID = testTypeID;
            LocalDrivingLicenseApplicationID = localDrivingLicenseAppID;
            AppointmentDate = appointmentDate;
            PaidFees = paidFees;
            CreatedByUserId = createdByUserId;
            IsLocked = isLocked;
            RetakeTestApplicationID = retakeTestApplicationID;
        }
    }
}