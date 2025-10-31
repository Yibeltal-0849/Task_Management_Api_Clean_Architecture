using MediatR;
using Task_Management.Application.DTOs;
using System.Collections.Generic;

namespace Task_Management.Application.Users.Queries.GetAllUsers
{
    public class GetAllUsersQuery : IRequest<List<UserDto>> { }
}
