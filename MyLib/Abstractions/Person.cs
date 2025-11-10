using System;
// Абстракція 

namespace AcademyCore.Abstractions
{
    public abstract class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }


        protected Person(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }


        public virtual string GetInfo()
        {
            return $"{FirstName} {LastName}";
        }
    }
}