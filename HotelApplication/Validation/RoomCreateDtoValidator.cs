using FluentValidation;
using HotelApplication.Models.Dtos.Room;

namespace HotelApplication.Validation
{
    public class RoomCreateDtoValidator : AbstractValidator<RoomCreateDto>
    {
        public RoomCreateDtoValidator() 
        {
            RuleFor(r => r.RoomNumber).NotEmpty().ExclusiveBetween(0, 10000).WithMessage("Номер кімнати має бути більше 0 та менше 10000");

            RuleFor(r => r.Type).IsInEnum().WithMessage("Оберіть коректний тип номера");
            
            RuleFor(r => r.Status).IsInEnum().WithMessage("Оберіть коректний статус номера");

            RuleFor(r => r.PricePerNight).GreaterThan(0).WithMessage("Ціна має бути більшою за 0")
               .InclusiveBetween(0, 10000).WithMessage("Ціна має бути в межах від 0 до 10000")
               .PrecisionScale(9, 2, true).WithMessage("Ціна може мати максимум 2 знаки після коми та 7 знаків до коми");

            RuleFor(r => r.Capacity).InclusiveBetween(1, 10).WithMessage("Місткість в номерах має бути в межах від 1 до 10 осіб");

            RuleFor(r => r.Description).MaximumLength(500).WithMessage("Максимальна довжина опису - 500 символів.");
        }
    }
}
