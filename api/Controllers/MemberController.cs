using api.Controllers.Helpers;
using api.DTOs;
using api.Interfaces;
using api.Models;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

public class MemberController(IMemberRepository memberRepository) : BaseApiController
{
    [HttpGet("get-all")]
    public async Task<ActionResult<List<MemberDto>>> GetAll(CancellationToken cancellationToken)
    {
        List<Student>? students = await memberRepository.GetAllAsync(cancellationToken);

        if (students is null)
            return NoContent();

        List<MemberDto> memberDtos = [];

        foreach (Student student in students)
        {
            MemberDto memberDto = new(
                Email: student.Email,
                UserName: student.UserName,
                Password: student.Password,
                ConfirmPassword: student.ConfirmPassword,
                Age: student.Age,
                Gender: student.Gender
            );

            memberDtos.Add(memberDto);
        }

        return memberDtos;
    }

    [HttpGet("get-by-username/{username}")]
    public async Task<ActionResult<MemberDto?>> GetByUserName(string username, CancellationToken cancellationToken)
    {
        MemberDto? memberDto = await memberRepository.GetByUserNameAsync(username, cancellationToken);

        if (memberDto is null)
            return BadRequest("User not found");

        return memberDto;
    } 
}
