namespace StudentApi.Services
{
    public interface IOpenAIService
    {
        Task<string> ConvertToSqlAsync(string naturalLanguageQuery);
        bool IsQuerySafe(string sql);
    }
}
