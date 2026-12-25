using homework17.Database;
using homework17.Models;

namespace homework17.Services;

public class GroupService : BaseService<Group>
{
    private readonly AcademyDb academyDb;

    public GroupService(AcademyDb academyDb)
    {
        this.academyDb = academyDb;
    }

    public override void Add(Group obj)
    {
        academyDb.Groups.Add(obj);
    }

    public override void Delete(int id)
    {
        var group = GetById(id);
        if (group != null)
        {
            academyDb.Groups.Remove(group);
        }
    }

    public override List<Group> GetAll()
    {
        return academyDb.Groups.ToList();
    }

    public override Group? GetById(int id)
    {
        return academyDb.Groups.FirstOrDefault(x => x.Id == id);
    }

    public override void Update(int id, Group obj)
    {
        var oldGroup = GetById(id);
        if (oldGroup != null)
        {
            academyDb.Groups.Remove(oldGroup);
            academyDb.Groups.Add(obj);
        }
    }
}