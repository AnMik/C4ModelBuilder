using C4ModelBuilder.Attributes;

namespace C4ModelBuilder.Sample.Target
{
    public interface IMapper
    {
        Task MapAsync(CancellationToken ct);
    }

    [C4Component("Object mapping", technology: "AutoMapper")]
    public sealed class AutoMapper : IMapper
    {
        public Task MapAsync(CancellationToken ct) => Task.CompletedTask;
    }
}
