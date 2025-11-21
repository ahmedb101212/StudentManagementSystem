namespace StudentManagementSystem.Models
{
    public class LoginResponse
    {
        public string Message { get; set; }
        public string Token { get; set; }
        public string Role { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
    }
}