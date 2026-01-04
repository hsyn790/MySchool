using System.Security.Cryptography.X509Certificates;
using api.DTOs;
using api.Interfaces;
using api.Models;
using api.Settings;
using MongoDB.Driver;

namespace api.Repositorys;

public class UserRepository : IUserRepository
{
    #region Db and Token Settings
    private readonly IMongoCollection<Student> _collection;
    // constructor - dependency injections
    public UserRepository(IMongoClient client, IMongoDbSettings dbSettings)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<Student>("students");
    }
    #endregion
    public async Task<MemberDto?> UpdateByIdAsync(string studentId, Student userInput, CancellationToken cancellationToken)
    {
        UpdateDefinition<Student> updateDef = Builders<Student>.Update
            .Set(student => student.Email, userInput.Email.Trim().ToLower());

        await _collection.UpdateOneAsync(student 
            => student.Id == studentId, updateDef, null, cancellationToken);

        Student student = await _collection.Find(student => student.Id == studentId).FirstOrDefaultAsync(cancellationToken);

        if (student is null)
            return null;

        MemberDto memberDto = new(
            Email: student.Email,
            UserName: student.UserName,
            Password: student.Password,
            ConfirmPassword: student.ConfirmPassword,
            Age: student.Age,
            Gender: student.Gender
        );

        return memberDto;
    }
}
