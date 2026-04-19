using StudentApi.Models;
using StudentApi.DTOs;

namespace StudentApi.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentDto>> GetAllStudentsAsync();
        Task<StudentDto?> GetStudentByIdAsync(int id);
        Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto);
        Task<bool> UpdateStudentAsync(int id, CreateStudentDto updateStudentDto);
        Task<bool> DeleteStudentAsync(int id);
        Task<IEnumerable<dynamic>> ExecuteQueryAsync(string sql);
    }
}
