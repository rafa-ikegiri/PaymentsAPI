using Microsoft.Extensions.DependencyInjection;
using PaymentsAPI.Application.Interfaces;
using PaymentsAPI.Application.Services;

namespace PaymentsAPI.Application.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IPaymentService, PaymentService>();

        return services;
    }
}