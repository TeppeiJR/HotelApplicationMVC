using FluentValidation;
using HotelApplication.Models.ViewModels;

namespace HotelApplication.Validation
{
    public class RegisterViewModelValidator : AbstractValidator<RegisterViewModel>
    {
        public RegisterViewModelValidator() 
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("Ім'я є обов'язковим")
                .Length(2, 50).WithMessage("Ім'я має бути від 2 до 50 символів")
                .Matches(@"^[а-яА-ЯіІїЇєЄґҐa-zA-Z\s'-]+$").WithMessage("Ім'я може містити тільки літери, пробіли, дефіси та апострофи");

            RuleFor(x => x.LastName).NotEmpty().WithMessage("Прізвище є обов'язковим")
                .Length(2, 50).WithMessage("Прізвище має бути від 2 до 50 символів")
                .Matches(@"^[а-яА-ЯіІїЇєЄґҐa-zA-Z\s'-]+$").WithMessage("Прізвище може містити тільки літери, пробіли, дефіси та апострофи"); ;

            RuleFor(x => x.Age).InclusiveBetween(18, 120).WithMessage("Вік має бути в межах від 18 до 120 років");

            RuleFor(x => x.Email).NotEmpty().WithMessage("Email є обов'язковим")
                .EmailAddress().WithMessage("Невірний формат email адреси")
                .MaximumLength(100).WithMessage("Email не може бути довшим за 100 символів");

            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Телефон є обов'язковим")
                .Matches(@"^\+380\d{9}$").WithMessage("Телефон має бути в форматі +380XXXXXXXXX")
                .MaximumLength(20).WithMessage("Номер телефону не може бути довшим за 20 символів");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Пароль є обов'язковим")
                .MinimumLength(6).WithMessage("Пароль має бути мінімум 6 символів");

            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.Password).WithMessage("Паролі не співпадають");
        }
    }
}
