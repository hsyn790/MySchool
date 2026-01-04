using api.Controllers.Helpers;
using api.DTOs;
using api.Interfaces;
using api.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace api.Controllers;

public class StudentsController(IStudentsRepository studentsRepository) : BaseApiController
{
    [HttpPost("register")]
    public async Task<ActionResult<StudentDto>> Register(Student userInput, CancellationToken cancellationToken)
    {
        if (userInput.Password != userInput.ConfirmPassword)
            return BadRequest("Your password do not match.");

        StudentDto? studentDto = await studentsRepository.RegisterAsync(userInput, cancellationToken);

        if (studentDto is null)
            return BadRequest("This user name is already taken.");

        return Ok(studentDto);
    }

    [HttpPost("login")]
    public async Task<ActionResult<StudentDto?>> Login(LoginDto userInput, CancellationToken cancellationToken)
    {
        StudentDto? studentDto = await studentsRepository.LoginAsync(userInput, cancellationToken);

        if (studentDto is null)
            return BadRequest("Email or Password is wrong");

        return studentDto;
    }

    [HttpDelete("delete/{studentId}")]
    public async Task<ActionResult<DeleteResult>> DeleteById(string studentId, CancellationToken cancellationToken)
    {
        DeleteResult? deleteResult = await studentsRepository.DeleteByIdAsync(studentId, cancellationToken);

        if (deleteResult is null)
            return BadRequest("Operation failed");

        return deleteResult;
    }
}

