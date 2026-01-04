using api.DTOs;
using api.Models;

namespace api.Interfaces;

public interface IUserRepository
{
    public Task<MemberDto?> UpdateByIdAsync(string studentId, Student userInput, CancellationToken cancellationToken); // به روز رسانی دانش آموز موجود
}
