using AcademyCore.Abstractions;


namespace AcademyIO.Logic.FileService 
{
    public interface IFileService<T> where T : Person
    {
        void SaveData(string path, T[] persons);
        T[] LoadData(string path);
    }
}