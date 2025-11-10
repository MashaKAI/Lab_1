using System.Text.RegularExpressions;
using AcademyCore.Abstractions;
using AcademyCore.Entities;

namespace AcademyIO.Logic
{
    public class StudentOperations
    {
        protected readonly List<Person> _people = new List<Person>();


        protected void PercentageFirstCourseFromOtherCities()
        {
            int firstCourseCount = 0;
            int fromOtherCitiesCount = 0;

            foreach (var p in _people)
            {
                if (p is Student s && s.Course == 1)
                {
                    firstCourseCount++;
                    if (!string.IsNullOrWhiteSpace(s.ArrivalCity) &&
                        s.ArrivalCity.Trim().ToLower() != "kyiv")
                    {
                        fromOtherCitiesCount++;
                    }
                }
            }

            if (firstCourseCount == 0)
            {
                Console.WriteLine("No first course students in data.");
                return;
            }

            double percent = (double)fromOtherCitiesCount / firstCourseCount * 100;
            Console.WriteLine($"First course students from other cities: {fromOtherCitiesCount}/{firstCourseCount} ({percent:F2}%)");
             
    
            foreach (var p in _people)
            {
                if (p is Student s && s.Course == 1 &&
                    !string.IsNullOrWhiteSpace(s.ArrivalCity) &&
                    s.ArrivalCity.Trim().ToLower() != "kyiv")
                {
                    Console.WriteLine(s.GetInfo());
                }
            }
        }
    }


    public class ValidatorRegex
    {
        public static bool IsValidStudentId(string id)
        {
            return Regex.IsMatch(id, @"^[A-Z]{2}\d{6}$"); 
        }
    }
}
