using MediatR;
using AutoMapper;
using Task_Management.Application.Interfaces;
using Task_Management.Application.DTOs;

namespace Task_Management.Application.Users.Queries.GetAllUsers
{
    public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserDto>>
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;

        public GetAllUsersQueryHandler(IUserRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

        public async Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _repo.GetAllUsersAsync();
            return _mapper.Map<List<UserDto>>(users);
        }
    }
}
