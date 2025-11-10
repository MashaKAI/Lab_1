using AcademyCore.Abstractions;
using AcademyCore.Entities;


namespace AcademyIO.Logic
{
    public static class Parser
    {
        public static Person[] Parse(string[] lines)
        {
            int count = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].StartsWith("Student") ||
                    lines[i].StartsWith("TaxiDriver") ||
                    lines[i].StartsWith("Acrobat"))
                    count++;
            }

            Person[] persons = new Person[count];
            int index = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                if (line.StartsWith("Student"))
                {
                    string firstname = "", lastname = "", arrivalCity = "", studentId = "", passportSeries = "";
                    int course = 0;

                    for (int j = i + 2; j < lines.Length; j++)
                    {
                        string l = lines[j].Trim();
                        if (l.StartsWith("};")) { i = j; break; }

                        var parts = l.Split(':');
                        if (parts.Length < 2) continue;

                        string key = parts[0].Replace("\"", "").Trim();
                        string val = parts[1].Replace("\"", "").Replace(",", "").Trim();

                        switch (key)
                        {
                            case "firstname": firstname = val; break;
                            case "lastname": lastname = val; break;
                            case "course": int.TryParse(val, out course); break;
                            case "studentId": studentId = val; break;
                            case "arrivalCity": arrivalCity = val; break;
                            case "passport": passportSeries = val; break;
                        }
                    }
 
                    persons[index++] = new Student(firstname, lastname, course, studentId, arrivalCity, passportSeries);
                }

                else if (line.StartsWith("TaxiDriver"))
                {
                    string firstname = "", lastname = "", licenseNumber = "";

                    for (int j = i + 2; j < lines.Length; j++)
                    {
                        string l = lines[j].Trim();
                        if (l.StartsWith("};")) { i = j; break; }

                        var parts = l.Split(':');
                        if (parts.Length < 2) continue;

                        string key = parts[0].Replace("\"", "").Trim();
                        string val = parts[1].Replace("\"", "").Replace(",", "").Trim();

                        switch (key)
                        {
                            case "firstname": firstname = val; break;
                            case "lastname": lastname = val; break;
                            case "licenseNumber": licenseNumber = val; break;
                        }
                    }

                    persons[index++] = new TaxiDriver(firstname, lastname, licenseNumber);
                }

                else if (line.StartsWith("Acrobat"))
                {
                    string firstname = "", lastname = "", stageName = "";

                    for (int j = i + 2; j < lines.Length; j++)
                    {
                        string l = lines[j].Trim();
                        if (l.StartsWith("};")) { i = j; break; }

                        var parts = l.Split(':');
                        if (parts.Length < 2) continue;

                        string key = parts[0].Replace("\"", "").Trim();
                        string val = parts[1].Replace("\"", "").Replace(",", "").Trim();

                        switch (key)
                        {
                            case "firstname": firstname = val; break;
                            case "lastname": lastname = val; break;
                            case "stageName": stageName = val; break;
                        }
                    }

                    persons[index++] = new Acrobat(firstname, lastname, stageName);
                }
            }

            return persons;
        }
    }
}
