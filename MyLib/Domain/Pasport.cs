// Композиція

namespace AcademyCore.Domain
{
    public class Passport
    {
        public string SeriesNumber { get; private set; }


        public Passport(string seriesNumber)
        {
            SeriesNumber = seriesNumber;
        }
    }
}