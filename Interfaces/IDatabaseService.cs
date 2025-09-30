
namespace PyxisNice.Interfaces
{
    public interface IDatabaseService
    {
        Task ExecuteProcedureAsync(string procedureName, string parameterName, string parameterValue);
    }
}
