using PyxisNice.Interfaces;
using PyxisNice.Utils;

public class FileService : IFileService
{

    public void DeleteFileInDirectory(string directoryFile, string nameFile)
    {
        if (Directory.Exists(directoryFile))
        {
            string file = Path.Combine(directoryFile, nameFile);
            //Console.WriteLine(file);
            if (File.Exists(file))
            {
                File.Delete(file);
                ConsoleWriteLine($"Arquivo deletado: {file}");
            }
            else
            {
                ConsoleWriteLine($"Arquivo não existe: {file}");
            }
        }
        else
        {
            ConsoleWriteLine($"Diretório não encontrado: {directoryFile}");
        }
    }

    public void DeleteAllFilesInDirectory(string directoryPath)
    {
        if (Directory.Exists(directoryPath))
        {
            var files = Directory.GetFiles(directoryPath);
            foreach (var file in files)
            {
                File.Delete(file);
                ConsoleWriteLine($"Arquivo deletado: {file}");
            }
        }
        else
        {
            ConsoleWriteLine($"Diretório não encontrado: {directoryPath}");
        }
    }

    public void MoveFile(string sourceFilePath, string destinationFilePath)
    {
        // Verifique se o arquivo de origem existe
        if (!File.Exists(sourceFilePath))
        {
            ConsoleWriteLine("O arquivo de origem não existe.");
            return;
        }

        // Verifique se o caminho de destino é válido
        var destinationDirectory = Path.GetDirectoryName(destinationFilePath);
        if (!Directory.Exists(destinationDirectory))
        {
            ConsoleWriteLine("O diretório de destino não existe.");
            return;
        }

        // Mova o arquivo para o novo caminho
        File.Move(sourceFilePath, destinationFilePath, true);
        LoggerUtils.ConsoleWriteLine($"Arquivo movido para: {destinationFilePath}");
    }

    public static void Delete(string filePath, string newFileContent)
    {
        // Verifique se o arquivo existe
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            LoggerUtils.ConsoleWriteLine($"Arquivo deletado: {filePath}");
        }
    }

    public static void RenameFile(string filePath, string newFileName)
    {
        var directory = Path.GetDirectoryName(filePath);
        var newFilePath = Path.Combine(directory!, newFileName);

        // Verifique se o novo nome do arquivo é válido
        if (Path.GetInvalidFileNameChars().Any(c => newFileName.Contains(c)))
        {
            LoggerUtils.ConsoleWriteLine("O novo nome do arquivo contém caracteres inválidos.");
            return;
        }

        // Verifique se o arquivo já existe
        if (File.Exists(newFilePath))
        {
            LoggerUtils.ConsoleWriteLine("Um arquivo com o novo nome já existe.");
            return;
        }

        File.Move(filePath, newFilePath);
        LoggerUtils.ConsoleWriteLine($"Arquivo renomeado para: {newFileName}");
    }

    public void ConsoleWriteLine(string message)
    {
        LoggerUtils.ConsoleWriteLine(message);
    }
}