using FixLog.Api.Features.Auth.Domain;
using FixLog.Api.Features.Auth.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.IntegrationTests.Features.Auth;

public sealed class UserRepositoryTests(DatabaseFixture database) : IClassFixture<DatabaseFixture>
{
    [Fact]
    public async Task Given_RegisteredEmail_When_AddingAnotherUser_Then_KeepsOnlyTheFirst()
    {
        // Given
        var ct = TestContext.Current.CancellationToken;
        var existingUser = await database.AddUserAsync();
        await using var operationContext = database.CreateDbContext();
        var repository = new UserRepository(operationContext);

        // When
        var act = () => repository.AddAsync(new User { Email = existingUser.Email, PasswordHash = "other-hash" }, ct);

        // Then
        await Assert.ThrowsAsync<EmailAlreadyRegisteredException>(act);
        await using var assertionContext = database.CreateDbContext();
        var savedUser = Assert.Single(await assertionContext.Users.Where(user => user.Email == existingUser.Email).ToListAsync(ct));
        Assert.Equal(existingUser.PasswordHash, savedUser.PasswordHash);
    }
}
