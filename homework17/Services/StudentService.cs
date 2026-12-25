using homework17.Database;
using homework17.Models;

namespace homework17.Services;

public class StudentService : BaseService<Student>
{
    private readonly AcademyDb academyDb;

    public StudentService(AcademyDb academyDb)
    {
        this.academyDb = academyDb;
    }

    public override void Add(Student obj)
    {
        academyDb.Students.Add(obj);
    }

    public override void Delete(int id)
    {
        var student = GetById(id);
        if (student != null)
        {
            academyDb.Students.Remove(student);
        }
    }

    public override List<Student> GetAll()
    {
        return academyDb.Students.ToList();
    }

    public override Student? GetById(int id)
    {
        return academyDb.Students.FirstOrDefault(x => x.Id == id);
    }

    public override void Update(int id, Student obj)
    {
        var oldStudent = GetById(id);
        if (oldStudent != null)
        {
            academyDb.Students.Remove(oldStudent);
            academyDb.Students.Add(obj);
        }
    }
}