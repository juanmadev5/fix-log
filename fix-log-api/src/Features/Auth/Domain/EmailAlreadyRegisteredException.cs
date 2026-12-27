namespace FixLog.Api.Features.Auth.Domain;

public sealed class EmailAlreadyRegisteredException() : Exception("An account with this email already exists.");
