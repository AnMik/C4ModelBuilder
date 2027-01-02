namespace C4ModelBuilder.Sample.Target.Domain
{
    public interface IUserService
    {
        Task<User[]> GetUsersAsync(CancellationToken ct);
    }
}
