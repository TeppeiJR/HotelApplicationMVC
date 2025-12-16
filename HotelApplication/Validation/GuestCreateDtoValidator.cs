using FluentValidation;
using HotelApplication.Models.Dtos.Guest;

namespace HotelApplication.Validation
{
    public class GuestCreateDtoValidator : AbstractValidator<GuestCreateDto>
    {
        public GuestCreateDtoValidator() 
        {
            RuleFor(v => v.FirstName).NotEmpty().WithMessage("Ім'я є обов'язковим")
                .Length(2, 50).WithMessage("Ім'я має бути від 2 до 50 символів")
                .Matches(@"^[а-яА-ЯіІїЇєЄґҐa-zA-Z\s'-]+$").WithMessage("Ім'я може містити тільки літери, пробіли, дефіси та апострофи");

            RuleFor(v => v.LastName).NotEmpty().WithMessage("Прізвище є обов'язковим")
                .Length(2, 50).WithMessage("Прізвище має бути від 2 до 50 символів")
                .Matches(@"^[а-яА-ЯіІїЇєЄґҐa-zA-Z\s'-]+$").WithMessage("Прізвище може містити тільки літери, пробіли, дефіси та апострофи"); ;

            RuleFor(v => v.Age).InclusiveBetween(18, 120).WithMessage("Вік має бути в межах від 18 до 120 років");

            RuleFor(v => v.Email).NotEmpty().WithMessage("Email є обов'язковим")
                .EmailAddress().WithMessage("Невірний формат email адреси")
                .MaximumLength(100).WithMessage("Email не може бути довшим за 100 символів");

            RuleFor(v => v.Phone).NotEmpty().WithMessage("Телефон є обов'язковим")
                .Matches(@"^\+380\d{9}$").WithMessage("Телефон має бути в форматі +380XXXXXXXXX")
                .MaximumLength(20).WithMessage("Номер телефону не може бути довшим за 20 символів");
        }
    }
}
