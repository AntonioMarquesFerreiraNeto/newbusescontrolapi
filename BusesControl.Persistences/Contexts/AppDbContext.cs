using BusesControl.Entities.Keys.v1;
using BusesControl.Entities.Models.v1;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BusesControl.Persistence.Contexts;

public class AppDbContext : IdentityDbContext<UserModel, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<BusModel> Buses { get; set; }
    public DbSet<ColorModel> Colors { get; set; }
    public DbSet<CustomerModel> Customers { get; set; }
    public DbSet<ContractModel> Contracts { get; set; }
    public DbSet<ContactModel> Contacts { get; set; }
    public DbSet<ContractDescriptionModel> ContractDescriptions { get; set; }
    public DbSet<ContractBusReplacementModel> ContractBusReplacements { get; set; }
    public DbSet<ContractDriverReplacementModel> ContractDriverReplacements { get; set; }
    public DbSet<CustomerContractModel> CustomersContract { get; set; }
    public DbSet<EmployeeModel> Employees { get; set; }
    public DbSet<SettingPanelModel> SettingsPanel { get; set; }
    public DbSet<ResetPasswordSecurityCodeModel> ResetPasswordsSecurityCode { get; set; }
    public DbSet<UserRegistrationQueueModel> UsersRegistrationQueue { get; set; }
    public DbSet<UserRegistrationSecurityCodeModel> UsersRegistrationSecurityCode { get; set; }
    public DbSet<FinancialModel> Financials { get; set; }
    public DbSet<InvoiceModel> Invoices { get; set; }
    public DbSet<InvoiceExpenseModel> InvoicesExpense { get; set; }
    public DbSet<SavedCardModel> SavedCards { get; set; }
    public DbSet<TerminationModel> Terminations { get; set; }
    public DbSet<WebhookModel> Webhooks { get; set; }
    public DbSet<SupplierModel> Suppliers { get; set; }
    public DbSet<NotificationModel> Notifications { get; set; }
    public DbSet<SupportTicketModel> SupportTickets { get; set; }
    public DbSet<SupportTicketMessageModel> SupportTicketMessages { get; set; }
    public DbSet<FeatureFlagModel> FeatureFlags { get; set; }
    public DbSet<TwoFaModel> TwoFas { get; set; }
    public DbSet<ExportModel> Exports { get; set; }

    public override DbSet<UserModel> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        var createdAtFixed = DateTime.Parse("2025-08-09 14:49");

        base.OnModelCreating(builder);

        builder.Entity<UserModel>(entity => {
            entity.ToTable("Users");
        });

        builder.Entity<IdentityRole<Guid>>(entity => {
            entity.ToTable("Roles");
        });

        builder.Entity<IdentityUserRole<Guid>>(entity => {
            entity.ToTable("UserRoles");
        });

        builder.Entity<IdentityUserClaim<Guid>>(entity => {
            entity.ToTable("UserClaims");
        });

        builder.Entity<IdentityUserLogin<Guid>>(entity => {
            entity.ToTable("UserLogins");
        });

        builder.Entity<IdentityRoleClaim<Guid>>(entity => {
            entity.ToTable("RoleClaims");
        });

        builder.Entity<IdentityUserToken<Guid>>(entity => {
            entity.ToTable("UserTokens");
        });

        builder.Entity<UserRegistrationQueueModel>()
            .HasOne(x => x.Requester)
            .WithMany()
            .HasForeignKey(x => x.RequesterId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<UserRegistrationQueueModel>()
            .HasOne(x => x.Approved)
            .WithMany()
            .HasForeignKey(x => x.ApprovedId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<UserRegistrationQueueModel>()
            .HasOne(x => x.Employee)
            .WithMany()
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<BusModel>()
            .HasOne(x => x.Color)
            .WithMany()
            .HasForeignKey(x => x.ColorId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<ContractModel>()
            .HasOne(x => x.SettingPanel)
            .WithMany()
            .HasForeignKey(x => x.SettingPanelId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<FinancialModel>()
            .HasOne(x => x.SettingPanel)
            .WithMany()
            .HasForeignKey(x => x.SettingPanelId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<ContractModel>()
            .HasOne(x => x.ContractDescription)
            .WithMany()
            .HasForeignKey(x => x.ContractDescriptionId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<SupportTicketModel>()
            .HasOne(x => x.Employee)
            .WithMany()
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<ContractBusReplacementModel>()
            .HasOne(x => x.Contract)
            .WithMany()
            .HasForeignKey(x => x.ContractId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<ContractDriverReplacementModel>()
            .HasOne(x => x.Contract)
            .WithMany()
            .HasForeignKey(x => x.ContractId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Entity<FeatureFlagModel>().HasData(
            new FeatureFlagModel { Id = Guid.Parse("70cb67f1-2ce3-47e3-892c-b8ba144a1aac"), Key = FeatureFlagKey.AutomatedPayment, Name = "Processamento de pagamentos automáticos", CreatedAt = createdAtFixed, Enabled = true },
            new FeatureFlagModel { Id = Guid.Parse("043d8647-27d8-475f-865b-7ca006f49f4e"), Key = FeatureFlagKey.AutomatedOverdueInvoiceProcessing, Name = "Processamento de faturas vencidas", CreatedAt = createdAtFixed, Enabled = true },
            new FeatureFlagModel { Id = Guid.Parse("4f810771-5945-46ee-86e9-0b9f3cff186a"), Key = FeatureFlagKey.AutomatedContractFinalization, Name = "Finalização automática de contratos", CreatedAt = createdAtFixed, Enabled = true },
            new FeatureFlagModel { Id = Guid.Parse("c0e27d51-cd40-47ff-be6c-8b35afaa6d6d"), Key = FeatureFlagKey.AutomatedCancelProcessTermination, Name = "Cancelamento e encerramento de processos", CreatedAt = createdAtFixed, Enabled = true },
            new FeatureFlagModel { Id = Guid.Parse("a6bfe8a3-580f-4713-8b62-1c06558a83ae"), Key = FeatureFlagKey.AutomatedChangeWebhook, Name = "Atualização automática de webhooks", CreatedAt = createdAtFixed, Enabled = true },
            new FeatureFlagModel { Id = Guid.Parse("9777feed-16c5-436f-ab2e-8d7ee1765475"), Key = FeatureFlagKey.AutomatedRemoveExportExpired, Name = "Remove exportações expiradas do sistema e do azure", CreatedAt = createdAtFixed, Enabled = true },
            new FeatureFlagModel { Id = Guid.Parse("305cff5f-527c-42a9-90b8-6d5ad636d514"), Key = FeatureFlagKey.TwoFaEnabled, Name = "Exigir autenticação de dois fatores", CreatedAt = createdAtFixed, Enabled = false }
        );
    }
}
