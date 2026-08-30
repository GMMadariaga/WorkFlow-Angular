using MediatR;

namespace WorkFlow.Application.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<LoginResult>;

public record LoginResult(string Token, UserDto User);

public record UserDto(Guid Id, string FullName, string Email, string Role);
