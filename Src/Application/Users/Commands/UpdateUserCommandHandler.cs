using MediatR;
using AutoMapper;
using Task_Management.Application.Interfaces;
// using Task_Management.Application.Common.Interfaces;
using Task_Management.Domain.Entities;
using TaskManagement.Application.Common.Interfaces;

namespace Task_Management.Application.Users.Commands.UpdateUser
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand,string>
    {
        private readonly IUserRepository _repo;
        private readonly IPasswordHasher _hasher;

        public UpdateUserCommandHandler(IUserRepository repo, IPasswordHasher hasher)
        {
            _repo = repo;
            _hasher = hasher;
        }

        public async Task<string> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repo.GetUserByIdAsync(request.UserId);
            if (existing == null) throw new KeyNotFoundException("User not found");

            existing.UserName = request.UpdateUserDto.UserName;
            existing.Email = request.UpdateUserDto.Email;
            existing.Role = request.UpdateUserDto.Role;
            existing.Status = request.UpdateUserDto.Status;

            if (!string.IsNullOrEmpty(request.UpdateUserDto.Password))
            {
                existing.PasswordHash = _hasher.Hash(request.UpdateUserDto.Password);
            }

             return await _repo.UpdateUserAsync(request.UserId, existing);
           
        }
    }
}
