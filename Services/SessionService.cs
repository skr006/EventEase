namespace EventEase.Services
{
    public class SessionService
    {
        public bool IsLoggedIn { get; set; }

        public string UserName { get; set; } = string.Empty;
    }
}