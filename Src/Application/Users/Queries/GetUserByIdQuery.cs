using MediatR;
using Task_Management.Application.DTOs;

namespace Task_Management.Application.Users.Queries.GetUserById
{
    public class GetUserByIdQuery : IRequest<UserDto?>
    {
        public int UserId { get; set; }
        public GetUserByIdQuery(int id) => UserId = id;
    }
}
