using FluentValidation;
using HotelApplication.Models.Dtos.Service;

namespace HotelApplication.Validation
{
    public class ServiceCreateDtoValidator : AbstractValidator<ServiceCreateDto>
    {
        public ServiceCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Назва послуги обов'язкова").MaximumLength(100);
            RuleFor(x => x.Price).GreaterThanOrEqualTo(0).WithMessage("Ціна не може бути меншою за 0");
            RuleFor(x => x.Description).MaximumLength(500);
        }
    }
}
