using api.DTOs;
using api.Models;
using MongoDB.Driver;

namespace api.Interfaces;

public interface IStudentsRepository
{
    public Task<StudentDto?> RegisterAsync(Student userInput, CancellationToken cancellationToken); // اضافه کردن دانش  آموز جدید
    public Task<StudentDto?> LoginAsync(LoginDto userInput, CancellationToken cancellationToken); // ورود دانش آموز
    public Task<DeleteResult?> DeleteByIdAsync(string studentId, CancellationToken cancellationToken); // Id حذف دانش آموز با
}
