using api.Controllers.Helpers;
using api.DTOs;
using api.Interfaces;
using api.Models;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

public class UserController(IUserRepository userRepository) : BaseApiController
{
    [HttpPut("update-by-id/{studentId}")]
    public async Task<ActionResult<MemberDto?>> UpdateById(string studentId, Student userInput, CancellationToken cancellationToken)
    {
        MemberDto? memberDto = await userRepository.UpdateByIdAsync(studentId, userInput, cancellationToken);

        if (memberDto is null)
            return BadRequest("Operation filed.");

        return memberDto;
    }
}
