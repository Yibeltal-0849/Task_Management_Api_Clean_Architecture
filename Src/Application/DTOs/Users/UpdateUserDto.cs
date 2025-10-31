namespace Task_Management.Application.DTOs
{
    public class UpdateUserDto
    {
        public string UserName { get; set; } = "";
        public string Email { get; set; } = "";
        // Optional - empty means no change
        public string? Password { get; set; }
        public string Role { get; set; } = "User";
        public string Status { get; set; } = "Active";
    }
}
