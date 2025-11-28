

namespace PyxisNice.Interfaces
{
    public interface IFileService
    {
        void DeleteFileInDirectory(string directoryFile, string nameFile);
        void DeleteAllFilesInDirectory(string directory);
        void MoveFile(string sourcePath, string destinationPath);
        void ConsoleWriteLine(string message);
    }
}
