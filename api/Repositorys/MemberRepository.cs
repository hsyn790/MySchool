using api.DTOs;
using api.Interfaces;
using api.Models;
using api.Settings;
using MongoDB.Bson;
using MongoDB.Driver;

namespace api.Repositorys;

public class MemberRepository : IMemberRepository
{
    #region Db and Token Settings
    private readonly IMongoCollection<Student> _collection;
    // constructor - dependency injections
    public MemberRepository(IMongoClient client, IMongoDbSettings dbSettings)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<Student>("students");
    }
    #endregion
    public async Task<List<Student>> GetAllAsync(CancellationToken cancellationToken)
    {
        List<Student> students = await _collection.Find(new BsonDocument()).ToListAsync(cancellationToken);

        return students;
    }

    public async Task<MemberDto?> GetByUserNameAsync(string userName, CancellationToken cancellationToken)
    {
        Student? student = await _collection.Find(doc => doc.UserName == userName).FirstOrDefaultAsync(cancellationToken);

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
