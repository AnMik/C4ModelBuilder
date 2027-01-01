using C4ModelBuilder.Sample.Target.Domain;

namespace C4ModelBuilder.Sample.Target.Infrastructure
{
    public interface IUserDataSource
    {
        Task<User[]> FetchAll(CancellationToken ct);
    }
}
