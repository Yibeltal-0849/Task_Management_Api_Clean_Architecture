using MediatR;
using AutoMapper;
using Task_Management.Application.Interfaces;

using Task_Management.Application.DTOs;
using TaskManagement.Application.Common.Interfaces;

namespace Task_Management.Application.Users.Queries.ValidateUserLogin
{
    public class ValidateUserLoginQueryHandler : IRequestHandler<ValidateUserLoginQuery, UserDto?>
    {
        private readonly IUserRepository _repo;
        private readonly IPasswordHasher _hasher;
        private readonly IMapper _mapper;

        public ValidateUserLoginQueryHandler(IUserRepository repo, IPasswordHasher hasher, IMapper mapper)
        {
            _repo = repo; _hasher = hasher; _mapper = mapper;
        }

        public async Task<UserDto?> Handle(ValidateUserLoginQuery request, CancellationToken cancellationToken)
        {
            // We will ask repository for user by email and then verify password; repository can offer a GetByEmail method,
            // but to keep minimal changes, use GetAll or add a method GetByEmailAsync — recommended to add it.
            var user = (await _repo.GetAllUsersAsync()).FirstOrDefault(u => u.Email == request.Email);
            if (user == null) return null;

            if (_hasher.Verify(request.Password, user.PasswordHash))
            {
                return _mapper.Map<UserDto>(user);
            }

            return null;
        }
    }
}
