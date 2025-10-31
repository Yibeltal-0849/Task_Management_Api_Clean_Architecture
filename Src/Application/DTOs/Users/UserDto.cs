namespace Task_Management.Application.DTOs
{
    public class UserDto
    {
        public int UserID { get; set; }
        public string UserName { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "";
        public string Status { get; set; } = "";
    }
}
