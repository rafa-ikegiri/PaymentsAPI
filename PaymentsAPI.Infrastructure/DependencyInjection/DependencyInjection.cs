using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PaymentsAPI.Domain.Interfaces;
using PaymentsAPI.Infrastructure.Messaging;
using PaymentsAPI.Infrastructure.Persistence;
using PaymentsAPI.Infrastructure.Repositories;


namespace PaymentsAPI.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
    this IServiceCollection services,
    IConfiguration configuration)
    {
        services.AddDbContext<PaymentDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString(
                    "DefaultConnection")));

        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddSingleton<PaymentConsumer>();
        services.AddSingleton<PaymentProcessedPublisher>();

        return services;
    }
}