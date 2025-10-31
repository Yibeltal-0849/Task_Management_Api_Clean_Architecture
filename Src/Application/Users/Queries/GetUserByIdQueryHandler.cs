using MediatR;
using AutoMapper;
using Task_Management.Application.Interfaces;
using Task_Management.Application.DTOs;

namespace Task_Management.Application.Users.Queries.GetUserById
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;

        public GetUserByIdQueryHandler(IUserRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

        public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _repo.GetUserByIdAsync(request.UserId);
            return user == null ? null : _mapper.Map<UserDto>(user);
        }
    }
}
