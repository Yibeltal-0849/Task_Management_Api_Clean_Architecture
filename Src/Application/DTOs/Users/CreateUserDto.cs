namespace Task_Management.Application.DTOs
{
    public class CreateUserDto
    {
        public string UserName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "User";
        public string Status { get; set; } = "Active";
    }
}
