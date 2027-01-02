using C4ModelBuilder.Sample.Target.Domain;

namespace C4ModelBuilder.Sample.Target.Application
{
    public interface IUserApplication
    {
        Task<User[]> GetUsersAsync(CancellationToken ct);
    }
}
