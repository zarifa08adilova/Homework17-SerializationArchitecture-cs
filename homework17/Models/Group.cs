namespace homework17.Models
{
    public class Group : BaseModel
    {
        public string GroupName { get; set; } = "";
        public List<Student> Students { get; set; } = new();
    }
}
