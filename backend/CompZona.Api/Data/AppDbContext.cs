using Microsoft.EntityFrameworkCore;
using CompZona.Api.Models;
using CompZona.Api.Features.AdminAuth;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace CompZona.Api.Data
{
    public class AppDbContext : IdentityUserContext<AdminUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<AdminSession> AdminSessions => Set<AdminSession>();
        public DbSet<AdminAuditEvent> AdminAuditEvents => Set<AdminAuditEvent>();

        public DbSet<ChatSession> ChatSessions => Set<ChatSession>();
        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<AdminSession>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.SecurityStamp).HasMaxLength(128);
                entity.HasOne<AdminUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(x => new { x.UserId, x.ExpiresAt });
            });
            modelBuilder.Entity<AdminAuditEvent>(entity =>
            {
                entity.Property(x => x.Action).HasMaxLength(40);
                entity.Property(x => x.UserId).HasMaxLength(450);
                entity.Property(x => x.Actor).HasMaxLength(128);
                entity.HasIndex(x => x.At);
            });

            modelBuilder.Entity<Order>(e =>
            {
                e.ToTable("Orders", table => table.HasCheckConstraint("CK_Orders_Total", "\"Total\" BETWEEN 0 AND 10000000000000"));
                e.OwnsOne(o => o.Customer);
                e.OwnsOne(o => o.Delivery);

                e.Property(o => o.IdempotencyKey)
                    .HasMaxLength(120);
                e.Property(o => o.CheckoutFingerprint).HasMaxLength(64);
                e.Property(o => o.Version).IsConcurrencyToken();

                e.HasIndex(o => o.IdempotencyKey)
                    .IsUnique();

                e.HasMany(o => o.Items)
                    .WithOne(i => i.Order)
                    .HasForeignKey(i => i.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.ApplyConfiguration(new Configurations.ProductConfiguration());

            modelBuilder.Entity<Cart>(e =>
            {
                e.HasKey(x => x.Id);

                e.HasMany(x => x.Items)
                    .WithOne(i => i.Cart)
                    .HasForeignKey(i => i.CartId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
                e.Property(x => x.UpdatedAt).HasDefaultValueSql("now()");
            });

            modelBuilder.Entity<CartItem>(e =>
            {
                e.ToTable("CartItems", table => table.HasCheckConstraint("CK_CartItems_Values",
                    """ "Qty" BETWEEN 1 AND 1000 AND "Price" BETWEEN 0 AND 100000000 AND "ProductId" > 0 """.Trim()));
                e.Property<bool>("IsLegacyDuplicate").ValueGeneratedOnAddOrUpdate();
                e.HasIndex(item => item.CartId);
                e.HasIndex(nameof(CartItem.CartId), nameof(CartItem.ProductId))
                    .IsUnique().HasFilter("NOT \"IsLegacyDuplicate\"");
                e.Property(x => x.Title).HasMaxLength(400);
                e.Property(x => x.Sku).HasMaxLength(120);
                e.Property(x => x.Image).HasColumnType("text");
            });

            modelBuilder.Entity<ChatSession>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .HasMaxLength(120)
                    .IsRequired();

                entity.Property(x => x.Phone)
                    .HasMaxLength(64)
                    .IsRequired();

                entity.Property(x => x.CreatedAtUtc).IsRequired();
                entity.Property(x => x.UpdatedAtUtc).IsRequired();
                entity.Property(x => x.GuestAccessHash).HasMaxLength(64);
            });

            modelBuilder.Entity<ChatMessage>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Text)
                    .HasMaxLength(4000)
                    .IsRequired();

                entity.Property(x => x.CreatedAtUtc).IsRequired();

                entity.HasOne(x => x.Session)
                    .WithMany(x => x.Messages)
                    .HasForeignKey(x => x.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(x => x.SessionId);
                entity.HasIndex(x => new { x.SessionId, x.Id });
                entity.HasIndex(x => x.TelegramAdminMessageId);
                entity.HasIndex(x => new { x.TelegramReplyChatId, x.TelegramReplyMessageId }).IsUnique();
            });

            modelBuilder.Entity<NotificationJob>(entity =>
            {
                entity.ToTable("NotificationJobs", table => table.HasCheckConstraint(
                    "CK_NotificationJobs_OneTarget", """("OrderId" IS NULL) <> ("ChatMessageId" IS NULL)"""));
                entity.HasOne(x => x.Order).WithMany().HasForeignKey(x => x.OrderId);
                entity.HasOne(x => x.ChatMessage).WithMany().HasForeignKey(x => x.ChatMessageId);
                entity.Property(x => x.Attempts).IsConcurrencyToken();
                entity.HasIndex(x => new { x.NextAttemptUtc, x.Id }).HasFilter("\"DeliveredAtUtc\" IS NULL");
            });

            modelBuilder.Entity<Order>().HasIndex(order => new { order.Date, order.Id });
            modelBuilder.Entity<TelegramPollingCheckpoint>(entity =>
            {
                entity.ToTable("TelegramPollingCheckpoints", table => table.HasCheckConstraint(
                    "CK_TelegramPollingCheckpoints_Values", "\"BotId\" > 0 AND \"SupportChatId\" <> 0 AND \"NextOffset\" >= 0"));
                entity.HasKey(item => item.BotId);
                entity.Property(item => item.BotId).ValueGeneratedNever();
            });
            modelBuilder.Entity<TelegramUpdateReceipt>(entity =>
            {
                entity.ToTable("TelegramUpdateReceipts", table => table.HasCheckConstraint(
                    "CK_TelegramUpdateReceipts_UpdateId", "\"UpdateId\" >= 0"));
                entity.HasKey(item => new { item.BotId, item.UpdateId });
                entity.HasOne<TelegramPollingCheckpoint>().WithMany().HasForeignKey(item => item.BotId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<OrderItem>().ToTable("OrderItem", table => table.HasCheckConstraint("CK_OrderItem_Values",
                """ "Qty" BETWEEN 1 AND 1000 AND "Price" BETWEEN 0 AND 100000000 AND "ProductId" > 0 """.Trim()));
            modelBuilder.Entity<OrderChange>(entity =>
            {
                entity.ToTable("OrderChanges");
                entity.HasOne(change => change.Order).WithMany().HasForeignKey(change => change.OrderId)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.Property(change => change.Actor).HasMaxLength(128);
                entity.Property(change => change.PreviousStatus).HasMaxLength(24);
                entity.Property(change => change.Status).HasMaxLength(24);
            });
        }
    }
}
