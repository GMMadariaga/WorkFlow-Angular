using MediatR;

namespace WorkFlow.Application.Auth.Commands.Register;

public record RegisterCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password) : IRequest<RegisterResult>;

public record RegisterResult(Guid UserId, string Email);
