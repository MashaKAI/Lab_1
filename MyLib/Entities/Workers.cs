using System;

using AcademyCore.Abstractions;


namespace AcademyCore.Entities
{
    public class TaxiDriver : Person
    {
        public string LicenseNumber { get; set; }


        public TaxiDriver(string firstName, string lastName, string licenseNumber)
        : base(firstName, lastName)
        {
            LicenseNumber = licenseNumber;
        }


        public string Drive()
        {
            return $"{FirstName} {LastName} drives taxi (license {LicenseNumber}).";
        }


        public override string GetInfo()
        {
            return $"TaxiDriver: {FirstName} {LastName}, License: {LicenseNumber}";
        }
    }

    public class Acrobat : Person, IDancer
    {
        public string StageName { get; set; }


        public Acrobat(string firstName, string lastName, string stageName)
        : base(firstName, lastName)
        {
            StageName = stageName;
        }

        public string Dance()
        {
            return $"{FirstName} {LastName} (" + StageName + ") performs dance.";
        }

        public override string GetInfo()
        {
            return $"Acrobat: {FirstName} {LastName}, StageName: {StageName}";
        }
    }
}