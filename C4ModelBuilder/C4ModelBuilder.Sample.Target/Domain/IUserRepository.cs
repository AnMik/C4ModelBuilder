namespace C4ModelBuilder.Sample.Target.Domain
{
    public interface IUserRepository
    {
        Task<User[]> GetAll(CancellationToken ct);
    }
}
