using C4ModelBuilder.Attributes;
using C4ModelBuilder.Sample.Target.Application;
using C4ModelBuilder.Sample.Target.Domain;
using C4ModelBuilder.Sample.Target.Infrastructure;

namespace C4ModelBuilder.Sample.Target.Presentation
{
    [C4Component("Main page: list users and send welcome", isRoot: true, technology: "ASP.NET Core")]
    public sealed class HomeController
    {
        private readonly Rds.Cqrs.Queries.IQueryService _queryService;
        private readonly IUserApplication _userApplication;
        private readonly ISmsGateway _smsGateway;
        private readonly IMapper _mapper;

        public HomeController(
            Rds.Cqrs.Queries.IQueryService queryService,
            IUserApplication userApplication,
            ISmsGateway smsGateway,
            IMapper mapper)
        {
            _queryService = queryService;
            _userApplication = userApplication;
            _smsGateway = smsGateway;
            _mapper = mapper;
        }

        [C4Component("Get users list with welcome message")]
        public async Task GetUsersAsync(CancellationToken ct)
        {
            var users = await _userApplication.GetUsersAsync(ct);
            await _mapper.MapAsync(ct);
            await _smsGateway.SendAsync("welcome", ct);
            await _queryService.Ask(new GetUsers(), ct);

            GC.KeepAlive(users);
        }
    }
}
