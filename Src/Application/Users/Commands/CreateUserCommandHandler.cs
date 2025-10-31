using MediatR;
using AutoMapper;
using Task_Management.Application.Interfaces;
// using Task_Management.Application.Common.Interfaces;
using Task_Management.Domain.Entities;
using Task_Management.Application.DTOs;
using Task_Management.Application.Users.Commands.CreateUser;
using TaskManagement.Application.Common.Interfaces;

namespace TaskManagement.Application.Users.Commands.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly IUserRepository _repo;
        private readonly IPasswordHasher _hasher;
        private readonly IMapper _mapper;

        public CreateUserCommandHandler(IUserRepository repo, IPasswordHasher hasher, IMapper mapper)
        {
            _repo = repo;
            _hasher = hasher;
            _mapper = mapper;
        }

        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var dto = request.CreateUserDto;
            
            var user = new User
            {
                UserName = dto.UserName,
                Email = dto.Email,
                PasswordHash = _hasher.Hash(dto.Password),
                Role = dto.Role,
                Status = dto.Status
            };

            await _repo.AddUserAsync(user);
            return _mapper.Map<UserDto>(user);
        }
    }
}
