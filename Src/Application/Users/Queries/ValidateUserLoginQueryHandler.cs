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
    // Use the new dedicated method for login
    var user = await _repo.GetUserByEmailForLoginAsync(request.Email);

    if (user == null || user.Status != "Active")
    {
        Console.WriteLine($"No active user found with email: {request.Email}");
        return null;
    }

    // Debug output
    Console.WriteLine("======================================");
    Console.WriteLine($"Request password: {request.Password}");
    Console.WriteLine($"Stored hash: {user.PasswordHash}");
    Console.WriteLine($"Verify result: {_hasher.Verify(request.Password, user.PasswordHash)}");
    Console.WriteLine("======================================");

    if (!_hasher.Verify(request.Password, user.PasswordHash))
    {
        Console.WriteLine("Password verification failed.");
        return null;
    }

    Console.WriteLine("Password verification succeeded!");
    
    // Return user without password hash
    var userDto = _mapper.Map<UserDto>(user);
    return userDto;
}


    }
}
