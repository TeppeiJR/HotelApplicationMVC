using FluentValidation;
using HotelApplication.Models.ViewModels;

namespace HotelApplication.Validation
{
    public class LoginViewModelValidator : AbstractValidator<LoginViewModel>
    {
        public LoginViewModelValidator()
        {
             RuleFor(x => x.Email).NotEmpty().WithMessage("Email є обов'язковим")
                .EmailAddress().WithMessage("Невірний формат email адреси")
                .MaximumLength(100).WithMessage("Email не може бути довшим за 100 символів");

            RuleFor(x => x.Password)
               .NotEmpty().WithMessage("Пароль є обов'язковим")
               .MinimumLength(6).WithMessage("Пароль має бути мінімум 6 символів");
        }
    }
}
