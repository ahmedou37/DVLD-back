using System.Collections.Generic;

namespace ModelProject
{
    public enum ApplicationType
    {
        NewLocalDrivingLicenseService = 1,
        RenewDrivingLicenseService = 2,
        ReplacementForLostDrivingLicense = 3,
        ReplacementForDamagedDrivingLicense = 4,
        ReleaseDetainedDrivingLicense = 5,
        NewInternationalLicense = 6,
        RetakeTest = 7
    }

    public enum TestType
    {
        VisionTest = 1,
        WrittenTheoryTest = 2,
        PracticalStreetTest = 3
    }

    public enum LicenseClass
    {
        SmallMotorcycle = 1,
        HeavyMotorcycle = 2,
        OrdinaryDriving = 3,
        Commercial = 4,
        Agricultural = 5,
        SmallMediumBus = 6,
        TruckHeavyVehicle = 7
    }

    //public static class EnumsFields
    //{
    //    private static readonly Dictionary<ApplicationType, decimal> _appFees = new Dictionary<ApplicationType, decimal>()
    //    {
    //        { ApplicationType.NewLocalDrivingLicenseService, 15.00m },
    //        { ApplicationType.RenewDrivingLicenseService, 7.00m },
    //        { ApplicationType.ReplacementForLostDrivingLicense, 10.00m },
    //        { ApplicationType.ReplacementForDamagedDrivingLicense, 5.00m },
    //        { ApplicationType.ReleaseDetainedDrivingLicense, 15.00m },
    //        { ApplicationType.NewInternationalLicense, 51.00m },
    //        { ApplicationType.RetakeTest, 5.00m }
    //    };

    //    private static readonly Dictionary<TestType, decimal> _testFees = new Dictionary<TestType, decimal>()
    //    {
    //        { TestType.VisionTest, 10.00m },
    //        { TestType.WrittenTheoryTest, 20.00m },
    //        { TestType.PracticalStreetTest, 35.00m }
    //    };

    //    private static readonly Dictionary<LicenseClass, decimal> _licenseClassFees = new Dictionary<LicenseClass, decimal>()
    //    {
    //        { LicenseClass.SmallMotorcycle, 15.00m },
    //        { LicenseClass.HeavyMotorcycle, 30.00m },
    //        { LicenseClass.OrdinaryDriving, 20.00m },
    //        { LicenseClass.Commercial, 20.00m },
    //        { LicenseClass.Agricultural, 50.00m },
    //        { LicenseClass.SmallMediumBus, 250.00m },
    //        { LicenseClass.TruckHeavyVehicle, 300.00m }
    //    };

    //    private static readonly Dictionary<LicenseClass, int> _licenseClassMinAge = new Dictionary<LicenseClass, int>()
    //    {
    //        { LicenseClass.SmallMotorcycle, 18 },
    //        { LicenseClass.HeavyMotorcycle, 21 },
    //        { LicenseClass.OrdinaryDriving, 18 },
    //        { LicenseClass.Commercial, 21 },
    //        { LicenseClass.Agricultural, 21 },
    //        { LicenseClass.SmallMediumBus, 21 },
    //        { LicenseClass.TruckHeavyVehicle, 21 }
    //    };

    //    private static readonly Dictionary<LicenseClass, int> _licenseClassValidity = new Dictionary<LicenseClass, int>()
    //    {
    //        { LicenseClass.SmallMotorcycle, 5 },
    //        { LicenseClass.HeavyMotorcycle, 5 },
    //        { LicenseClass.OrdinaryDriving, 10 },
    //        { LicenseClass.Commercial, 10 },
    //        { LicenseClass.Agricultural, 10 },
    //        { LicenseClass.SmallMediumBus, 10 },
    //        { LicenseClass.TruckHeavyVehicle, 10 }
    //    };


    //    public static decimal GetFees(this ApplicationType type)
    //    {
    //        return _appFees[type];
    //    }

    //    public static decimal GetFees(this TestType type)
    //    {
    //        return _testFees[type];
    //    }

    //    public static decimal GetFees(this LicenseClass type)
    //    {
    //        return _licenseClassFees[type];
    //    }

    //    public static int GetMinimumAge(this LicenseClass type)
    //    {
    //        return _licenseClassMinAge[type];
    //    }

    //    public static int GetValidityLength(this LicenseClass type)
    //    {
    //        return _licenseClassValidity[type];
    //    }
    //}
}