using WorkFlow.Domain.Entities;

namespace WorkFlow.Application.Auth.Interfaces;

/// <summary>
/// Abstraction for JWT generation. Implemented in Infrastructure.
/// Application layer depends on this interface, not on the concrete JWT library.
/// </summary>
public interface IJwtService
{
    string GenerateToken(User user);
    Guid? ValidateToken(string token);
}
