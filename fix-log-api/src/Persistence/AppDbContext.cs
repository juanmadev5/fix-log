using FixLog.Api.Features.Auth.Domain;
using FixLog.Api.Features.Customers.Domain;
using FixLog.Api.Features.Expenses.Domain;
using FixLog.Api.Features.Reports.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FixLog.Api.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options, TimeProvider timeProvider) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Expense> Expenses => Set<Expense>();

    public DbSet<Report> Reports => Set<Report>();

    public DbSet<User> Users => Set<User>();

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        SetTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        SetTimestamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureUser(modelBuilder.Entity<User>());
        ConfigureCustomer(modelBuilder.Entity<Customer>());
        ConfigureExpense(modelBuilder.Entity<Expense>());
        ConfigureReport(modelBuilder.Entity<Report>());
    }

    private static void ConfigureUser(EntityTypeBuilder<User> user)
    {
        user.ToTable("users");
        user.HasKey(userEntity => userEntity.Id);
        user.Property(userEntity => userEntity.Id).HasColumnName("id");
        user.Property(userEntity => userEntity.Email).HasColumnName("email");
        user.Property(userEntity => userEntity.PasswordHash).HasColumnName("password_hash");

        user.HasIndex(userEntity => userEntity.Email).IsUnique().HasDatabaseName("ix_users_email");
    }

    private static void ConfigureCustomer(EntityTypeBuilder<Customer> customer)
    {
        customer.ToTable("customers");
        customer.HasKey(customerEntity => customerEntity.Id);
        customer.Property(customerEntity => customerEntity.Id).HasColumnName("id");
        customer.Property(customerEntity => customerEntity.UserId).HasColumnName("user_id");
        customer.Property(customerEntity => customerEntity.Name).HasColumnName("name");
        customer.Property(customerEntity => customerEntity.Email).HasColumnName("email");
        customer.Property(customerEntity => customerEntity.PhoneNumber).HasColumnName("phone_number");
        ConfigureTimestamps(customer);

        customer.HasIndex(customerEntity => customerEntity.UserId).HasDatabaseName("ix_customers_user_id");
        customer.HasOne<User>().WithMany()
            .HasForeignKey(customerEntity => customerEntity.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureExpense(EntityTypeBuilder<Expense> expense)
    {
        expense.ToTable("expenses", table =>
        {
            table.HasCheckConstraint("expenses_price_check", "price > 0");
            table.HasCheckConstraint("expenses_quantity_check", "quantity > 0");
        });
        expense.HasKey(expenseEntity => expenseEntity.Id);
        expense.Property(expenseEntity => expenseEntity.Id).HasColumnName("id");
        expense.Property(expenseEntity => expenseEntity.UserId).HasColumnName("user_id");
        expense.Property(expenseEntity => expenseEntity.Title).HasColumnName("title");
        expense.Property(expenseEntity => expenseEntity.Details).HasColumnName("details");
        expense.Property(expenseEntity => expenseEntity.Price).HasColumnName("price");
        expense.Property(expenseEntity => expenseEntity.Quantity).HasColumnName("quantity");
        ConfigureTimestamps(expense);

        expense.HasIndex(expenseEntity => expenseEntity.UserId).HasDatabaseName("ix_expenses_user_id");
        expense.HasOne<User>().WithMany()
            .HasForeignKey(expenseEntity => expenseEntity.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureReport(EntityTypeBuilder<Report> report)
    {
        report.ToTable("reports", table => table.HasCheckConstraint("reports_cost_check", "cost >= 0"));
        report.HasKey(reportEntity => reportEntity.Id);
        report.Property(reportEntity => reportEntity.Id).HasColumnName("id");
        report.Property(reportEntity => reportEntity.UserId).HasColumnName("user_id");
        report.Property(reportEntity => reportEntity.CustomerId).HasColumnName("customer_id");
        report.Property(reportEntity => reportEntity.Date).HasColumnName("date");
        report.Property(reportEntity => reportEntity.Details).HasColumnName("details");
        report.Property(reportEntity => reportEntity.IsCompleted).HasColumnName("is_completed");
        report.Property(reportEntity => reportEntity.IsPaid).HasColumnName("is_paid");
        report.Property(reportEntity => reportEntity.Cost).HasColumnName("cost");
        ConfigureTimestamps(report);

        report.HasIndex(reportEntity => reportEntity.UserId).HasDatabaseName("ix_reports_user_id");
        report.HasIndex(reportEntity => reportEntity.CustomerId).HasDatabaseName("ix_reports_customer_id");
        report.HasOne<User>().WithMany()
            .HasForeignKey(reportEntity => reportEntity.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        report.HasOne<Customer>().WithMany()
            .HasForeignKey(reportEntity => reportEntity.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureTimestamps<TEntity>(EntityTypeBuilder<TEntity> entity)
        where TEntity : class, ITimestamped
    {
        entity.Property(timestamped => timestamped.CreatedAt).HasColumnName("created_at");
        entity.Property(timestamped => timestamped.UpdatedAt).HasColumnName("updated_at");
    }

    private void SetTimestamps()
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        foreach (var entry in ChangeTracker.Entries<ITimestamped>())
        {
            if (entry.State == EntityState.Added) entry.Entity.CreatedAt = now;
            if (entry.State is EntityState.Added or EntityState.Modified) entry.Entity.UpdatedAt = now;
        }
    }
}
