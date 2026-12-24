using BusesControl.Services.v1;
using BusesControl.Services.v1.Background;
using BusesControl.Services.v1.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace BusesControl.Services;

public static class RegisterServices
{
    public static WebApplicationBuilder ExecuteRegisterServices(this WebApplicationBuilder builder)
    {
        var jsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var isDevelopment = builder.Environment.IsDevelopment();

        builder.Services.AddSingleton(jsonSerializerOptions);

        var appSettingsSection = builder.Configuration.GetRequiredSection("AppSettings");
        builder.Services.Configure<AppSettings>(appSettingsSection);
        var appSettingsValue = appSettingsSection.Get<AppSettings>();

        builder.Services.Configure<DataProtectionTokenProviderOptions>(options => {
            options.TokenLifespan = TimeSpan.FromMinutes(appSettingsValue!.ResetPassword.ExpireResetToken);
        });

        builder.Services.AddStackExchangeRedisCache(options =>
        {
            options.ConfigurationOptions = new StackExchange.Redis.ConfigurationOptions
            {
                EndPoints = { appSettingsValue!.Redis.Host },
                Password = isDevelopment ? null : appSettingsValue!.Redis.Password,
                Ssl = isDevelopment == false,
                ConnectTimeout = 2000,
                AsyncTimeout = 2000,
                AbortOnConnectFail = false,
            };
        });

        builder.Services.AddScoped<IBusService, BusService>();
        builder.Services.AddScoped<ICacheService, CacheService>();
        builder.Services.AddScoped<IColorService, ColorService>();
        builder.Services.AddScoped<IContractService, ContractService>();
        builder.Services.AddScoped<IContractDescriptionService, ContractDescriptionService>();
        builder.Services.AddScoped<IContractBusReplacementService, ContractBusReplacementService>();
        builder.Services.AddScoped<IContractDriverReplacementService, ContractDriverReplacementService>();
        builder.Services.AddScoped<ICustomerService, CustomerService>();
        builder.Services.AddScoped<ICustomerContractService, CustomerContractService>();
        builder.Services.AddScoped<IViaCepIntegrationService, ViaCepIntegrationService>();
        builder.Services.AddScoped<IEmployeeService, EmployeeService>();
        builder.Services.AddScoped<ISettingPanelService, SettingPanelService>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<ITokenService, TokenService>();
        builder.Services.AddScoped<IUserRegistrationQueueService, UserRegistrationQueueService>();
        builder.Services.AddScoped<IPdfService, PdfService>();
        builder.Services.AddScoped<IEmailService, EmailService>();
        builder.Services.AddScoped<IFinancialService, FinancialService>();
        builder.Services.AddScoped<IInvoiceService, InvoiceService>();
        builder.Services.AddScoped<ISavedCardService, SavedCardService>();
        builder.Services.AddScoped<ISystemService, SystemService>();
        builder.Services.AddScoped<IWebhookService, WebhookService>();
        builder.Services.AddScoped<ITerminationService, TerminationService>();
        builder.Services.AddScoped<ISupplierService, SupplierService>();
        builder.Services.AddScoped<INotificationService, NotificationService>();
        builder.Services.AddScoped<IInvoiceExpenseService, InvoiceExpenseService>();
        builder.Services.AddScoped<ISupportTicketService, SupportTicketService>();
        builder.Services.AddScoped<ISupportTicketMessageService, SupportTicketMessageService>();
        builder.Services.AddScoped<IExcelService, ExcelService>();
        builder.Services.AddScoped<IGenerativeService, GenerativeService>();
        builder.Services.AddScoped<IContactService, ContactService>();
        builder.Services.AddScoped<IReportService, ReportService>();
        builder.Services.AddScoped<ITwoFaService, TwoFaService>();
        builder.Services.AddScoped<IAsaasService, AsaasService>();
        builder.Services.AddScoped<IExportService, ExportService>();

        builder.Services.AddHostedService<BackgroundTaskRoutineService>();

        var appSettings = builder.Configuration.GetSection("AppSettings");
        builder.Services.Configure<AppSettings>(appSettings);
        builder.Services.PostConfigure<AppSettings>(options =>
        {
            options.IsDevelopment = builder.Environment.IsDevelopment();
        });

        builder.Services.AddSingleton(serviceProvider => serviceProvider.GetRequiredService<IOptions<AppSettings>>().Value);
        builder.Services.AddSingleton<IRabbitMqService, RabbitMqService>();

        builder.Services.AddAutoMapper(cfg => {  }, AppDomain.CurrentDomain.GetAssemblies());

        return builder;
    }
}
