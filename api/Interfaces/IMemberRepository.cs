using api.DTOs;
using api.Models;

namespace api.Interfaces;

public interface IMemberRepository
{
    public Task<List<Student>> GetAllAsync(CancellationToken cancellationToken); // گرفتن همه دانش آموزان
    public Task<MemberDto?> GetByUserNameAsync(string userName, CancellationToken cancellationToken); // گرفتن دانش آموز با نام کاربری
}
