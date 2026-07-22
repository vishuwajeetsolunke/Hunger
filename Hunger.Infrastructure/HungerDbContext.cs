using Hunger.Domain.Common.Domain;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Hunger.Infrastructure
{
    public class HungerDbContext : DbContext, IUnitOfWork
    {
        private readonly IMediator _mediator;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private IDbContextTransaction? _currentTransaction = null;
        public int TenantId { get; }
        public int UserId { get; }
        public string UserName { get; } = string.Empty;
     
        public HungerDbContext(DbContextOptions<HungerDbContext> options, IMediator mediator, IHttpContextAccessor httpContextAccessor) : base(options)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException();

            if(_httpContextAccessor.HttpContext != null)
            {
                TenantId = Convert.ToInt32(_httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault(x => x.Type.Equals(UserClaimTypes.TennantId))?.Value);
                UserId = Convert.ToInt32(_httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault(x => x.Type.Equals(UserClaimTypes.UserId))?.Value);
                var userName = _httpContextAccessor?.HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "X-UserFullName");
                if (UserName is not null && userName.HasValue)
                    UserName = userName.Value.Value.ToString();
            }    
        }
        public async Task<bool> SaveEntitesAsync(CancellationToken cancellationToken = default)
        {
            // Dispatch Domain Events collection. 
         // Choices:
         // A) Right BEFORE committing data (EF SaveChanges) into the DB will make a single transaction including  
         // side effects from the domain event handlers which are using the same DbContext with "InstancePerLifetimeScope" or "scoped" lifetime
         // B) Right AFTER committing data (EF SaveChanges) into the DB will make multiple transactions. 
         // You will need to handle eventual consistency and compensatory actions in case of failures in any of the Handlers. 

            await _mediator.DispatchPrePersistenceDomainEventAsync(this);
           
            // After executing this line all the changes (from the Command Handler and Domain Event Handlers) 
            // performed through the DbContext will be committed 

            await SaveChangesAsync(cancellationToken);
           
            await _mediator.DispatchPostPersistenceDomainEventAsync(this);
            return true;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            LogDeletedEntites();
            LogUpdatedEntites();
            UpdatedClientAndAuditInfo();
            return await base.SaveChangesAsync(cancellationToken);
        }


 


    }
}
