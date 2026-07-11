using FluentValidation;
using PaymentsAPI.Contracts.Requests;

namespace PaymentsAPI.Application.Validators;

public class ProcessPaymentRequestValidator
    : AbstractValidator<ProcessPaymentRequest>
{
    public ProcessPaymentRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("Usuário é obrigatório.");

        RuleFor(x => x.GameId)
            .NotEmpty()
            .WithMessage("Jogo é obrigatório.");

        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("Valor deve ser maior que zero.");
    }
}