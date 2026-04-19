using OpenAI.Chat;
using System.Text.RegularExpressions;

namespace StudentApi.Services
{
    public class OpenAIService : IOpenAIService
    {
        private readonly ChatClient _client;
        private readonly ILogger<OpenAIService> _logger;
        private readonly string _model = "gpt-4o-mini"; // Using a common model

        public OpenAIService(IConfiguration configuration, ILogger<OpenAIService> logger)
        {
            _logger = logger;
            var apiKey = configuration["OpenAI:ApiKey"] ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? "dummy-key";
            _client = new ChatClient(_model, apiKey);
        }

        public async Task<string> ConvertToSqlAsync(string naturalLanguageQuery)
        {
            _logger.LogInformation("Converting NL to SQL: {Query}", naturalLanguageQuery);

            string systemPrompt = @"You are a SQL assistant. Convert the user's English query into a valid SQL Server query.
The table is named 'Students' with columns: Id (int), Name (nvarchar), Marks (int), Department (nvarchar).
Only return the SQL query, nothing else. No markdown blocks.";

            ChatCompletion completion = await _client.CompleteChatAsync(new ChatMessage[]
            {
                new SystemChatMessage(systemPrompt),
                new UserChatMessage(naturalLanguageQuery)
            });

            string sql = completion.Content[0].Text.Trim();

            // Basic cleanup in case it added markdown
            if (sql.StartsWith("```sql")) sql = sql.Replace("```sql", "");
            if (sql.StartsWith("```")) sql = sql.Replace("```", "");
            sql = sql.Trim();

            _logger.LogInformation("Generated SQL: {Sql}", sql);
            return sql;
        }

        public bool IsQuerySafe(string sql)
        {
            string[] dangerousKeywords = { "DROP", "DELETE", "UPDATE", "INSERT", "TRUNCATE", "ALTER", "CREATE", "EXEC", "GRANT", "REVOKE" };

            // Very basic validation - in a real app, this would be much more sophisticated
            // and likely use a SQL parser or strictly limit to SELECT.
            foreach (var keyword in dangerousKeywords)
            {
                if (Regex.IsMatch(sql, $@"\b{keyword}\b", RegexOptions.IgnoreCase))
                {
                    _logger.LogWarning("Dangerous keyword '{Keyword}' detected in SQL: {Sql}", keyword, sql);
                    return false;
                }
            }

            // Only allow SELECT queries for this specific feature
            if (!sql.TrimStart().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Query is not a SELECT statement: {Sql}", sql);
                return false;
            }

            return true;
        }
    }
}
