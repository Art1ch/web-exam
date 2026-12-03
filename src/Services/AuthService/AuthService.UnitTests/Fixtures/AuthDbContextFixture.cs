using AuthService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AuthService.UnitTests.Fixtures;

internal sealed class AuthDbContextFixture
{
    public static AuthDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AuthDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AuthDbContext(options);
    }
}
