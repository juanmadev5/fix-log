namespace FixLog.Api.Features.Auth.Domain;

public sealed class UserNotFoundException(int userId) : Exception($"User {userId} was not found.");
