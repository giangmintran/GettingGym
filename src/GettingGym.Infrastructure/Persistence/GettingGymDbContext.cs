using GettingGym.Domain.AdminAggregate;
using GettingGym.Domain.Common;
using GettingGym.Domain.GymAggregate;
using GettingGym.Domain.ParticipantAggregate;
using GettingGym.Domain.RoomAggregate;
using GettingGym.Domain.SessionAggregate;
using GettingGym.Domain.SubscriptionAggregate;
using GettingGym.Domain.TrainerAggregate;
using GettingGym.Infrastructure.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Reflection;

namespace GettingGym.Infrastructure.Persistence
{
    public class GettingGymDbContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DbSet<Subscription> Subscriptions { get; set; } = null!;
        public DbSet<Gym> Gyms { get; set; } = null!;
        public DbSet<Room> Rooms { get; set; } = null!;
        public DbSet<Session> Sessions { get; set; } = null!;
        public DbSet<Trainer> Trainers { get; set; } = null!;
        public DbSet<Participant> Participants { get; set; } = null!;
        public DbSet<Admin> Admins { get; set; } = null!;

        public GettingGymDbContext(DbContextOptions<GettingGymDbContext> options, IHttpContextAccessor httpContextAccessor) : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }

        public async override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var domainEvents = ChangeTracker.Entries<AggregateRoot>()
               .Select(entry => entry.Entity.PopDomainEvents())
               .SelectMany(x => x)
               .ToList();

            var result = await base.SaveChangesAsync(cancellationToken);

            Queue<IDomainEvent> domainEventsQueue = _httpContextAccessor.HttpContext.Items.TryGetValue(EventualConsistencyMiddleware.DomainEventsKey, out var value) &&
                value is Queue<IDomainEvent> existingDomainEvents
                    ? existingDomainEvents
                    : new();

            domainEvents.ForEach(domainEventsQueue.Enqueue);
            _httpContextAccessor.HttpContext.Items[EventualConsistencyMiddleware.DomainEventsKey] = domainEventsQueue;
            return result;
        }
    }
}
