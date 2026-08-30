using MediatR;
using WorkFlow.Application.Auth.Interfaces;
using WorkFlow.Domain.Interfaces;

namespace WorkFlow.Application.Auth.Commands.Login;

public sealed class LoginCommandHandler(
    IUserRepository userRepository,
    IJwtService jwtService)
    : IRequestHandler<LoginCommand, LoginResult>
{
    public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email.ToLower(), cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Account is deactivated.");

        var isValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        if (!isValid)
            throw new UnauthorizedAccessException("Invalid credentials.");

        var token = jwtService.GenerateToken(user);

        return new LoginResult(
            token,
            new UserDto(user.Id, user.FullName, user.Email, user.Role.ToString()));
    }
}
