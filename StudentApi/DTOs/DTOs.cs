namespace StudentApi.DTOs
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Marks { get; set; }
        public string Department { get; set; } = string.Empty;
    }

    public class CreateStudentDto
    {
        public string Name { get; set; } = string.Empty;
        public int Marks { get; set; }
        public string Department { get; set; } = string.Empty;
    }

    public class QueryRequest
    {
        public string Query { get; set; } = string.Empty;
    }

    public class QueryResponse
    {
        public string GeneratedSql { get; set; } = string.Empty;
        public object? Result { get; set; }
    }
}
