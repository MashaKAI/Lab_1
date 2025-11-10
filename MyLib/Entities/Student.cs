using AcademyCore.Abstractions;
using AcademyCore.Domain;

namespace AcademyCore.Entities
{
    public class Student : Person
    {
        public int Course { get; set; }
        public string StudentId { get; set; }
        public string ArrivalCity { get; set; }
        public Passport Passport { get; private set; }


        public Student(string firstName, string lastName, int course, string studentId, string arrivalCity, string passportSeries)
        : base(firstName, lastName)
        {
            Course = course;
            StudentId = studentId;
            ArrivalCity = arrivalCity;
            Passport = new Passport(passportSeries); // 
        }


        public string Study()
        {
            return $"{FirstName} {LastName} studies (course {Course}).";
        }


        public override string GetInfo()
        {
            return $"Student: {FirstName} {LastName}, Course: {Course}, StudentId: {StudentId}, ArrivalCity: {ArrivalCity}, Passport: {Passport.SeriesNumber}";
        }
    }
}