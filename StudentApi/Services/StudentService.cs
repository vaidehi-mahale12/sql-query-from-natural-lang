using StudentApi.Models;
using StudentApi.DTOs;
using StudentApi.Repositories;

namespace StudentApi.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IStudentRepository repository, ILogger<StudentService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
        {
            var students = await _repository.GetAllAsync();
            return students.Select(s => new StudentDto
            {
                Id = s.Id,
                Name = s.Name,
                Marks = s.Marks,
                Department = s.Department
            });
        }

        public async Task<StudentDto?> GetStudentByIdAsync(int id)
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null) return null;

            return new StudentDto
            {
                Id = student.Id,
                Name = student.Name,
                Marks = student.Marks,
                Department = student.Department
            };
        }

        public async Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto)
        {
            var student = new Student
            {
                Name = createStudentDto.Name,
                Marks = createStudentDto.Marks,
                Department = createStudentDto.Department
            };
            var created = await _repository.AddAsync(student);
            return new StudentDto
            {
                Id = created.Id,
                Name = created.Name,
                Marks = created.Marks,
                Department = created.Department
            };
        }

        public async Task<bool> UpdateStudentAsync(int id, CreateStudentDto updateStudentDto)
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null) return false;

            student.Name = updateStudentDto.Name;
            student.Marks = updateStudentDto.Marks;
            student.Department = updateStudentDto.Department;

            await _repository.UpdateAsync(student);
            return true;
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null) return false;

            await _repository.DeleteAsync(id);
            return true;
        }

        public async Task<IEnumerable<dynamic>> ExecuteQueryAsync(string sql)
        {
            _logger.LogInformation("Executing SQL: {Sql}", sql);
            try
            {
                var result = await _repository.ExecuteRawSqlAsync(sql);
                _logger.LogInformation("SQL executed successfully.");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing SQL: {Sql}", sql);
                throw;
            }
        }
    }
}
