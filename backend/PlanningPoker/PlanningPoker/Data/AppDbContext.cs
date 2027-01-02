using Microsoft.EntityFrameworkCore;
using PlanningPoker.Models;

namespace PlanningPoker.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<SessionTask> SessionTasks { get; set; }
        public DbSet<SessionParticipant> SessionParticipants { get; set; }
        public DbSet<VotingRound> VotingRounds { get; set; }
        public DbSet<Vote> Votes { get; set; }
        public DbSet<RoundStatistics> RoundStatistics { get; set; }
        public DbSet<TaskFinalEstimate> TaskFinalEstimates { get; set; }
        public DbSet<VoteHistory> VoteHistories { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> dbContextOptions) : base(dbContextOptions)
        { }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .Property(u => u.AvatarColor)
                .HasDefaultValue("#1E7656") 
                .HasMaxLength(7);

            modelBuilder.Entity<Session>()
                .HasIndex(s => s.InviteCode)
                .IsUnique();

            modelBuilder.Entity<SessionTask>()
                .HasOne(t => t.Session)
                .WithMany(s => s.Tasks)
                .HasForeignKey(t => t.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SessionParticipant>()
                .HasOne(p => p.Session)
                .WithMany(s => s.Participants)
                .HasForeignKey(p => p.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Session>()
                .HasOne(s => s.Owner)
                .WithMany()
                .HasForeignKey(s => s.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Session>()
                .HasOne(s => s.CurrentTask)
                .WithMany()
                .HasForeignKey(s => s.CurrentTaskId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Vote>()
                .HasIndex(v => new { v.RoundId, v.ParticipantId })
                .IsUnique();

            modelBuilder.Entity<VoteHistory>()
                .HasOne(h => h.Round)
                .WithMany()
                .HasForeignKey(h => h.RoundId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RoundStatistics>()
                .HasIndex(s => s.RoundId)
                .IsUnique();

            modelBuilder.Entity<VoteHistory>()
                .HasOne(h => h.Participant)
                .WithMany()
                .HasForeignKey(h => h.ParticipantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<VotingRound>()
                .HasOne(r => r.Session)
                .WithMany(s => s.Rounds)
                .HasForeignKey(r => r.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<VotingRound>()
                .HasOne(r => r.Task)
                .WithMany(t => t.Rounds)
                .HasForeignKey(r => r.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Vote>()
                .HasOne(v => v.Round)
                .WithMany(r => r.Votes)
                .HasForeignKey(v => v.RoundId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Vote>()
                .HasOne(v => v.Participant)
                .WithMany(p => p.Votes)
                .HasForeignKey(v => v.ParticipantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RoundStatistics>()
                .HasOne(s => s.Round)
                .WithMany(r => r.Statistics)
                .HasForeignKey(s => s.RoundId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TaskFinalEstimate>()
                .HasOne(e => e.Task)
                .WithMany(t => t.FinalEstimates)
                .HasForeignKey(e => e.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TaskFinalEstimate>()
                .HasOne(e => e.Round)
                .WithMany(r => r.FinalEstimates)
                .HasForeignKey(e => e.RoundId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<VotingRound>()
                .Property(r => r.Status)
                .IsConcurrencyToken();
        }
    }
}