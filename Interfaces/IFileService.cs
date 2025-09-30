

namespace PyxisNice.Interfaces
{
    public interface IFileService
    {
        void DeleteAllFilesInDirectory(string directory);
        void MoveFile(string sourcePath, string destinationPath);
        void ConsoleWriteLine(string message);
    }
}
