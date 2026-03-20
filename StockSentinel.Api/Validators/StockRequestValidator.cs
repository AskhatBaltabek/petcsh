using FluentValidation;
using StockSentinel.Api.DTOs.Requests;

namespace StockSentinel.Api.Validators;

public class StockRequestValidator : AbstractValidator<CreateStockRequest>
{
    public StockRequestValidator()
    {
        RuleFor(x => x.Symbol).NotEmpty().MaximumLength(10).WithMessage("Тикер не может быть пустым");
        RuleFor(x => x.Exchange).Must(x => x == "NASDAQ" || x == "KASE")
            .WithMessage("Мы работаем только с NASDAQ или KASE");
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Цена должна быть положительной");
        RuleFor(x => x.Currency).Length(3).NotEmpty();
        RuleFor(x => x.Description).MaximumLength(500);
    }
}