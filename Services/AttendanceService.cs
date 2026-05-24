namespace EventEase.Services
{
    public class AttendanceService
    {
        public List<string> RegisteredUsers { get; set; } = new();

        public void AddUser(string user)
        {
            if (!RegisteredUsers.Contains(user))
            {
                RegisteredUsers.Add(user);
            }
        }
    }
}