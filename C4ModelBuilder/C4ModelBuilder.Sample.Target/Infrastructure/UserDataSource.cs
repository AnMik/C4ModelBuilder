using C4ModelBuilder.Attributes;
using C4ModelBuilder.Sample.Target.Domain;

namespace C4ModelBuilder.Sample.Target.Infrastructure
{
    [C4Component("User data source (DB)", technology: "PostgreSQL")]
    public sealed class UserDataSource : IUserDataSource
    {
        public Task<User[]> FetchAll(CancellationToken ct) => Task.FromResult(Array.Empty<User>());
    }
}
