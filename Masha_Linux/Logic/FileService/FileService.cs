using AcademyCore.Entities;
using AcademyCore.Abstractions;


namespace AcademyIO.Logic.FileService
{
    public class FileService : IFileService<Person>
    {
        public void SaveData(string path, Person[] persons)
        {
            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            using var writer = new StreamWriter(fs);


            foreach (var p in persons)
            {
                if (p is Student s)
                {
                    writer.WriteLine($"Student {s.FirstName}{s.LastName}");
                    writer.WriteLine("{");
                    writer.WriteLine($"\"firstname\": \"{s.FirstName}\",");
                    writer.WriteLine($"\"lastname\": \"{s.LastName}\",");
                    writer.WriteLine($"\"course\": \"{s.Course}\",");
                    writer.WriteLine($"\"studentId\": \"{s.StudentId}\",");
                    writer.WriteLine($"\"arrivalCity\": \"{s.ArrivalCity}\",");
                    writer.WriteLine($"\"passport\": \"{s.Passport.SeriesNumber}\"");
                    writer.WriteLine("};");
                }
                else if (p is TaxiDriver td)
                {
                    writer.WriteLine($"TaxiDriver {td.FirstName}{td.LastName}");
                    writer.WriteLine("{");
                    writer.WriteLine($"\"firstname\": \"{td.FirstName}\",");
                    writer.WriteLine($"\"lastname\": \"{td.LastName}\",");
                    writer.WriteLine($"\"licenseNumber\": \"{td.LicenseNumber}\"");
                    writer.WriteLine("};");
                }
                else if (p is Acrobat a)
                {
                    writer.WriteLine($"Acrobat {a.FirstName}{a.LastName}");
                    writer.WriteLine("{");
                    writer.WriteLine($"\"firstname\": \"{a.FirstName}\",");
                    writer.WriteLine($"\"lastname\": \"{a.LastName}\",");
                    writer.WriteLine($"\"stageName\": \"{a.StageName}\"");
                    writer.WriteLine("};");
                }
            }


            writer.Flush();
        }


        public Person[] LoadData(string path)
        {
            if (!File.Exists(path)) return Array.Empty<Person>();


            var lines = File.ReadAllLines(path);
            return Parser.Parse(lines);
        }
    }
}