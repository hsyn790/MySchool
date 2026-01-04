using api.DTOs;
using api.Interfaces;
using api.Models;
using api.Settings;
using MongoDB.Driver;

namespace api.Repositorys;

public class StudentsRepository : IStudentsRepository
{
    #region Db and Token Settings
    private readonly IMongoCollection<Student> _collection;
    // constructor - dependency injections
    public StudentsRepository(IMongoClient client, IMongoDbSettings dbSettings)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<Student>("students");
    }
    #endregion

    public async Task<StudentDto?> RegisterAsync(Student userInput, CancellationToken cancellationToken)
    {
        Student? user = await _collection.Find(doc => doc.UserName == userInput.UserName).FirstOrDefaultAsync(cancellationToken);

        if (user is not null)
        {
            return null;
        }

        await _collection.InsertOneAsync(userInput, null, cancellationToken);

        StudentDto studentDto = new StudentDto(
            UserName: userInput.UserName,
            Age: userInput.Age
        );

        return studentDto;
    }

    public async Task<StudentDto?> LoginAsync(LoginDto userInput, CancellationToken cancellationToken)
    {
        Student student = await _collection.Find(doc =>
             doc.Password == userInput.Password && doc.UserName == userInput.UserName).FirstOrDefaultAsync(cancellationToken);

        if (student is null)
        {
            return null;
        }

        StudentDto? studentRes = new StudentDto
        (
            UserName: student.UserName,
            Age: student.Age
        );

        return studentRes;
    }

    public async Task<DeleteResult?> DeleteByIdAsync(string studentId, CancellationToken cancellationToken)
    {
        Student student = await _collection.Find<Student>(doc => doc.Id == studentId).FirstOrDefaultAsync(cancellationToken);

        if (student is null)
        {
            return null;
        }

        return await _collection.DeleteOneAsync<Student>(doc => doc.Id == studentId, cancellationToken);
    }

}