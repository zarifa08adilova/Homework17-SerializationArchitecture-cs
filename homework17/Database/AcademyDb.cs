using homework17.Models;

namespace homework17.Database
{
    public class AcademyDb
    {
        public List<Student> Students;
        public List<Group> Groups;

        public AcademyDb()
        {
            Students = new List<Student>();
            Groups = new List<Group>();
        }
    }
}
