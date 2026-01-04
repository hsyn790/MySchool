namespace api.DTOs;

public record MemberDto( //برای ثبت نام دانش آموز
    string Email,
    string UserName,
    string Password,
    string ConfirmPassword,
    int Age,
    string Gender
);