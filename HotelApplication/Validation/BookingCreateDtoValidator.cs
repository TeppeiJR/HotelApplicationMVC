using FluentValidation;
using HotelApplication.Models.Dtos.Booking;

namespace HotelApplication.Validation
{
    public class BookingCreateDtoValidator : AbstractValidator<BookingCreateDto>
    {
        public BookingCreateDtoValidator()
        {
            RuleFor(x => x.RoomId).GreaterThan(0).WithMessage("Оберіть кімнату");

            RuleFor(x => x.CheckInDate)
                .GreaterThanOrEqualTo(DateTime.Today).WithMessage("Дата заїзду не може бути в минулому");

            RuleFor(x => x.CheckOutDate)
                .GreaterThan(x => x.CheckInDate).WithMessage("Дата виїзду має бути пізніше дати заїзду");
        }
    }
}
