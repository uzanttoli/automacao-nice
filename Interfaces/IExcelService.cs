
namespace PyxisNice.Interfaces
{
    public interface IExcelService
    {
        void ConvertXlsxToCsv(string sourcePath, string destinationPath);

        void ConvertAndFormatExcelToCsv(string sourcePath, string destinationPath);
    }
}
