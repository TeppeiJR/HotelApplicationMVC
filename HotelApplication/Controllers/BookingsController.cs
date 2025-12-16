using AutoMapper;
using HotelApplication.Data;
using HotelApplication.Models.Dtos.Booking;
using HotelApplication.Models.Entities;
using HotelApplication.Repositories.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HotelApplication.Controllers
{

    [Authorize]
    public class BookingsController : Controller
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IGuestRepository _guestRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IMapper _mapper;

        public BookingsController(
            IBookingRepository bookingRepository,
            IRoomRepository roomRepository,
            IGuestRepository guestRepository,
            IServiceRepository serviceRepository,
            IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _roomRepository = roomRepository;
            _guestRepository = guestRepository;
            _serviceRepository = serviceRepository;
            _mapper = mapper;
        }

        private async Task LoadSelections(int? selectedRoomId = null)
        {
            var rooms = await _roomRepository.GetAll().ToListAsync();
            var services = await _serviceRepository.GetAll().ToListAsync();

            ViewBag.Services = services;

            var roomList = rooms.Select(r => new
            {
                Id = r.Id,
                DisplayText = $"#{r.RoomNumber} ({r.Type}) - {r.PricePerNight:N0} грн/ніч"
            });
            ViewBag.RoomId = new SelectList(roomList, "Id", "DisplayText", selectedRoomId);

            if (User.IsInRole("Admin"))
            {
                var guests = await _guestRepository.GetAll().ToListAsync();
                var guestList = guests.Select(g => new
                {
                    Id = g.Id,
                    FullName = $"{g.FirstName} {g.LastName} ({g.Email})"
                });
                ViewBag.GuestId = new SelectList(guestList, "Id", "FullName");
                ViewBag.ShowGuestSelector = true;
            }
            else
            {
                ViewBag.ShowGuestSelector = false;

                var userEmail = User.Identity.Name;
                var currentGuest = await _guestRepository.FindByEmailAsync(userEmail);

                if (currentGuest != null)
                {
                    ViewBag.CurrentGuestId = currentGuest.Id;
                    ViewBag.CurrentGuestName = $"{currentGuest.FirstName} {currentGuest.LastName}";
                }
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index(string searchEmail)
        {
            var bookings = await _bookingRepository.GetBookingsWithDetailsAsync(searchEmail);

            ViewBag.CurrentSearchEmail = searchEmail;

            var bookingDtos = _mapper.Map<IEnumerable<BookingDto>>(bookings);
            return View(bookingDtos);
        }

        public async Task<IActionResult> Create(int? roomId)
        {
            await LoadSelections(roomId);
            return View();
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> BookRoom(int roomId)
        {
            var room = await _roomRepository.FindAsync(roomId);
            if (room == null) return NotFound();

            ViewBag.Services = await _serviceRepository.GetAll().ToListAsync();

            var dto = new BookingCreateDto
            {
                RoomId = roomId,
                CheckInDate = DateTime.Today,
                CheckOutDate = DateTime.Today.AddDays(1)
            };

            ViewBag.RoomNumber = room.RoomNumber;
            ViewBag.RoomType = room.Type.ToString();
            ViewBag.Price = room.PricePerNight;
            ViewBag.Image = room.Image;

            return View(dto);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookRoom(BookingCreateDto bookingDto)
        {
            var userEmail = User.Identity.Name;
            var currentGuest = await _guestRepository.FindByEmailAsync(userEmail);

            if (currentGuest == null)
            {
                return RedirectToAction("Login", "Account");
            }

            bookingDto.GuestId = currentGuest.Id;

            if (bookingDto.CheckInDate >= bookingDto.CheckOutDate)
                ModelState.AddModelError("CheckOutDate", "Дата виїзду має бути пізніше дати заїзду.");

            if (bookingDto.CheckInDate < DateTime.Today)
                ModelState.AddModelError("CheckInDate", "Не можна бронювати в минулому.");

            var isOccupied = await _bookingRepository.GetAll()
                .AnyAsync(b => b.RoomId == bookingDto.RoomId
                               && !b.IsCancelled
                               && bookingDto.CheckInDate < b.CheckOutDate
                               && bookingDto.CheckOutDate > b.CheckInDate);

            if (isOccupied)
                ModelState.AddModelError("", "На жаль, на вибрані дати цей номер вже зайнятий.");

            if (!ModelState.IsValid)
            {
                var room = await _roomRepository.FindAsync(bookingDto.RoomId);
                ViewBag.RoomNumber = room?.RoomNumber;
                ViewBag.RoomType = room?.Type.ToString();
                ViewBag.Price = room?.PricePerNight;
                ViewBag.Services = await _serviceRepository.GetAll().ToListAsync();
                return View(bookingDto);
            }

            var booking = _mapper.Map<Booking>(bookingDto);

            var roomEntity = await _roomRepository.FindAsync(bookingDto.RoomId);
            int nights = (bookingDto.CheckOutDate - bookingDto.CheckInDate).Days;
            decimal roomPrice = roomEntity.PricePerNight * nights;
            decimal servicesPrice = 0;

            if (bookingDto.ServiceIds != null && bookingDto.ServiceIds.Any())
            {
                var selectedServices = await _serviceRepository.GetAll()
                    .Where(s => bookingDto.ServiceIds.Contains(s.Id))
                    .ToListAsync();

                foreach (var service in selectedServices)
                {
                    booking.BookingServices.Add(new BookingService { ServiceId = service.Id, Service = service, Booking = booking });
                    servicesPrice += service.Price;
                }
            }

            booking.TotalPrice = roomPrice + servicesPrice;

            await _bookingRepository.AddAsync(booking);

            TempData["Success"] = "Номер успішно заброньовано! Ви можете переглянути деталі в кабінеті.";

            return RedirectToAction("Profile", "Account");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(BookingCreateDto bookingDto)
        {
            if (bookingDto.CheckInDate >= bookingDto.CheckOutDate)
                ModelState.AddModelError("CheckOutDate", "Дата виїзду має бути пізніше дати заїзду.");

            if (bookingDto.CheckInDate < DateTime.Today)
                ModelState.AddModelError("CheckInDate", "Не можна забронювати номер у минулому.");

            var existingBookings = await _bookingRepository.GetAll()
                .Where(b => b.RoomId == bookingDto.RoomId && !b.IsCancelled)
                .ToListAsync();

            bool isOccupied = existingBookings.Any(b =>
                bookingDto.CheckInDate < b.CheckOutDate && bookingDto.CheckOutDate > b.CheckInDate);

            if (isOccupied)
                ModelState.AddModelError("", "У вибрані дати ця кімната вже зайнята.");

            if (!ModelState.IsValid)
            {
                await LoadSelections(bookingDto.RoomId);
                return View(bookingDto);
            }

            var booking = _mapper.Map<Booking>(bookingDto);

            var room = await _roomRepository.FindAsync(bookingDto.RoomId);
            decimal roomPrice = 0;
            if (room != null)
            {
                int nights = (bookingDto.CheckOutDate - bookingDto.CheckInDate).Days;
                if (nights < 1) nights = 1;
                roomPrice = room.PricePerNight * nights;
            }

            decimal servicesPrice = 0;

            if (bookingDto.ServiceIds != null && bookingDto.ServiceIds.Any())
            {
                var selectedServices = await _serviceRepository.GetAll()
                    .Where(s => bookingDto.ServiceIds.Contains(s.Id))
                    .ToListAsync();

                foreach (var service in selectedServices)
                {
                    var bookingService = new BookingService
                    {
                        ServiceId = service.Id,
                        Service = service,
                        Booking = booking
                    };

                    booking.BookingServices.Add(bookingService);
                    servicesPrice += service.Price;
                }
            }

            booking.TotalPrice = roomPrice + servicesPrice;

            await _bookingRepository.AddAsync(booking);

            TempData["Success"] = "Бронювання успішно створено!";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Cancel(int id)
        {
            var booking = await _bookingRepository.FindAsync(id);
            if (booking == null) return NotFound();

            booking.IsCancelled = true;
            await _bookingRepository.UpdateAsync(booking);

            TempData["Success"] = "Бронювання скасовано.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDeletePartial(int id)
        {
            var booking = await _bookingRepository.GetBookingWithDetailsAsync(id);
            if (booking == null) return NotFound();

            var dto = _mapper.Map<BookingDto>(booking);
            return PartialView("_BookingDeleteModal", dto);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _bookingRepository.FindAsync(id);
            if (booking != null)
            {
                await _bookingRepository.DeleteAsync(booking);
                TempData["Success"] = "Бронювання видалено.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDetailsPartial(int id)
        {
            var booking = await _bookingRepository.GetBookingWithDetailsAsync(id);

            if (booking == null) return NotFound();

            var dto = _mapper.Map<BookingDto>(booking);
            return PartialView("_BookingDetailsModal", dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ConfirmPayment(int id)
        {
            var booking = await _bookingRepository.FindAsync(id);
            if (booking == null) return NotFound();

            if (booking.IsCancelled)
            {
                TempData["Error"] = "Не можна оплатити скасоване бронювання.";
            }
            else
            {
                booking.IsPaid = true;
                await _bookingRepository.UpdateAsync(booking);
                TempData["Success"] = $"Бронювання #{id} успішно оплачено!";
            }

            return RedirectToAction(nameof(Index));
        }


    }
}
