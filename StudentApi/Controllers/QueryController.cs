using Microsoft.AspNetCore.Mvc;
using StudentApi.DTOs;
using StudentApi.Services;

namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QueryController : ControllerBase
    {
        private readonly IOpenAIService _openAiService;
        private readonly IStudentService _studentService;
        private readonly ILogger<QueryController> _logger;

        public QueryController(IOpenAIService openAiService, IStudentService studentService, ILogger<QueryController> logger)
        {
            _openAiService = openAiService;
            _studentService = studentService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<ActionResult<QueryResponse>> Query([FromBody] QueryRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Query))
            {
                return BadRequest("Query cannot be empty.");
            }

            try
            {
                string sql = await _openAiService.ConvertToSqlAsync(request.Query);

                if (!_openAiService.IsQuerySafe(sql))
                {
                    return BadRequest(new { Message = "The generated SQL query was deemed unsafe.", Sql = sql });
                }

                var results = await _studentService.ExecuteQueryAsync(sql);

                return Ok(new QueryResponse
                {
                    GeneratedSql = sql,
                    Result = results
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing NL query: {Query}", request.Query);
                return StatusCode(500, "An error occurred while processing your query.");
            }
        }
    }
}
