namespace TaskManager1
{
    public class UserProfiles
    {
        public int UserID { get; set; }
        public string UserName { get; set; }

        public List<string> Permissions { get; set; } = new();
        public List<string> Roles { get; set; } = new();
        
    }
}
