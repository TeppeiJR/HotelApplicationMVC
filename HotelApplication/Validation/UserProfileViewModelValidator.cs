using FluentValidation;
using HotelApplication.Models.ViewModels;

namespace HotelApplication.Validation
{
    public class UserProfileViewModelValidator : AbstractValidator<UserProfileViewModel>
    {
        public UserProfileViewModelValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Ім'я є обов'язковим")
                .Length(2, 50).WithMessage("Ім'я має бути від 2 до 50 символів")
                .Matches(@"^[а-яА-ЯіІїЇєЄґҐa-zA-Z\s'-]+$").WithMessage("Ім'я може містити тільки літери");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Прізвище є обов'язковим")
                .Length(2, 50).WithMessage("Прізвище має бути від 2 до 50 символів")
                .Matches(@"^[а-яА-ЯіІїЇєЄґҐa-zA-Z\s'-]+$").WithMessage("Прізвище може містити тільки літери");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Телефон є обов'язковим")
                .Matches(@"^\+380\d{9}$").WithMessage("Формат: +380xxxxxxxxx");

            RuleFor(x => x.Age)
                .InclusiveBetween(18, 120).WithMessage("Вік має бути від 18 до 120 років");
        }
    }
}
