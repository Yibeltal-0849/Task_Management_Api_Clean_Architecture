using MediatR;
using Task_Management.Application.DTOs;

namespace Task_Management.Application.Users.Queries.ValidateUserLogin
{
    public class ValidateUserLoginQuery : IRequest<UserDto?>
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public ValidateUserLoginQuery(string email, string password) { Email = email; Password = password; }
    }
}
