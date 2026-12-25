using homework17.Database;
using homework17.Models;
using homework17.Services;

class Program
{
    static void Main(string[] args)
    {
        AcademyDb academyDb = new AcademyDb();
        StudentService studentService = new StudentService(academyDb);
        GroupService groupService = new GroupService(academyDb);

        Student student = new Student() { Id = 1, Name = "nazim", Surname = "nazimli" };
        studentService.Add(student);

        Group group = new Group() { Id = 1, GroupName = "P101", Students = new List<Student>() };
        group.Students.Add(student);
        groupService.Add(group);

        var group1 = groupService.GetById(group.Id);
        if (group1 != null)
        {
            Console.WriteLine(group1.Id + "-" + group1.GroupName);

            foreach (var item in group1.Students)
            {
                Console.WriteLine(item.Id + "-" + item.Name + " " + item.Surname);
            }
        }
    }
}