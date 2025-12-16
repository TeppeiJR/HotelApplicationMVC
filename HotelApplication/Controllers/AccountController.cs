using AutoMapper;
using HotelApplication.Models.Dtos.Booking;
using HotelApplication.Models.Entities;
using HotelApplication.Models.ViewModels;
using HotelApplication.Repositories.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Text;

namespace HotelApplication.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IGuestRepository _guestRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IMapper _mapper;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IGuestRepository guestRepository, IBookingRepository bookingRepository, IMapper mapper)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _guestRepository = guestRepository;
            _bookingRepository = bookingRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, isPersistent: false, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Невірний логін або пароль.");
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Age = model.Age,
                PhoneNumber = model.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "User");

                var existingGuest = await _guestRepository.FindByEmailAsync(model.Email);

                if (existingGuest == null)
                {
                    var newGuest = new Guest
                    {
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        Age = model.Age,
                        Email = model.Email,
                        Phone = model.PhoneNumber
                    };
                    await _guestRepository.AddAsync(newGuest);
                }
                else
                {
                    existingGuest.FirstName = model.FirstName;
                    existingGuest.LastName = model.LastName;
                    existingGuest.Age = model.Age;
                    existingGuest.Phone = model.PhoneNumber;

                    await _guestRepository.UpdateAsync(existingGuest);
                }

                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }


        [Authorize] 
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var bookings = await _bookingRepository.GetBookingsByEmailAsync(user.Email);
            var bookingDtos = _mapper.Map<IEnumerable<BookingDto>>(bookings);

            var model = new UserProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Age = user.Age,
                BookingHistory = bookingDtos
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(UserProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var bookings = await _bookingRepository.GetBookingsByEmailAsync(model.Email);
                model.BookingHistory = _mapper.Map<IEnumerable<BookingDto>>(bookings);
                return View("Profile", model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;
            user.Age = model.Age;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                var guest = await _guestRepository.FindByEmailAsync(user.Email);
                if (guest != null)
                {
                    guest.FirstName = model.FirstName;
                    guest.LastName = model.LastName;
                    guest.Phone = model.PhoneNumber;
                    guest.Age = model.Age;
                    await _guestRepository.UpdateAsync(guest);
                }

                TempData["Success"] = "Профіль успішно оновлено!";
                return RedirectToAction(nameof(Profile));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            var history = await _bookingRepository.GetBookingsByEmailAsync(model.Email);
            model.BookingHistory = _mapper.Map<IEnumerable<BookingDto>>(history);

            return View("Profile", model);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> BookingDetails(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var booking = await _bookingRepository.GetAll()
                .Include(b => b.Room)
                .Include(b => b.Guest)
                .Include(b => b.BookingServices)
                    .ThenInclude(bs => bs.Service)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            if (booking.Guest.Email != user.Email)
            {
                return Forbid();
            }

            var bookingDto = _mapper.Map<BookingDto>(booking);
            return View(bookingDto);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PayBooking(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var booking = await _bookingRepository.GetAll()
                .Include(b => b.Guest)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null || booking.Guest.Email != user.Email) return NotFound();
            if (booking.IsCancelled)
            {
                TempData["Error"] = "Неможливо оплатити скасоване бронювання.";
                return RedirectToAction(nameof(Profile));
            }

            booking.IsPaid = true;
            await _bookingRepository.UpdateAsync(booking);

            TempData["Success"] = $"Бронювання #{id} успішно оплачено!";
            return RedirectToAction(nameof(Profile));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var booking = await _bookingRepository.GetAll()
                .Include(b => b.Guest)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null || booking.Guest.Email != user.Email) return NotFound();

            if (booking.CheckOutDate < DateTime.Today)
            {
                TempData["Error"] = "Неможливо скасувати завершене бронювання.";
                return RedirectToAction(nameof(Profile));
            }

            booking.IsCancelled = true; 

            await _bookingRepository.UpdateAsync(booking);

            TempData["Success"] = $"Бронювання #{id} скасовано.";
            return RedirectToAction(nameof(Profile));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> DownloadReceipt(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var booking = await _bookingRepository.GetAll()
                .Include(b => b.Room)
                .Include(b => b.Guest)
                .Include(b => b.BookingServices)
                    .ThenInclude(bs => bs.Service)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null || booking.Guest.Email != user.Email) return NotFound();

            var sb = new StringBuilder();
            sb.AppendLine("========================================");
            sb.AppendLine("              GRAND HOTEL               ");
            sb.AppendLine("        КВИТАНЦІЯ ПРО БРОНЮВАННЯ        ");
            sb.AppendLine("========================================");
            sb.AppendLine($"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Номер бронювання: #{booking.Id}");
            sb.AppendLine($"Гість:            {booking.Guest.FirstName} {booking.Guest.LastName}");
            sb.AppendLine($"Телефон:          {booking.Guest.Phone}");
            sb.AppendLine("----------------------------------------");
            sb.AppendLine("ОПИС:");

            int nights = (booking.CheckOutDate - booking.CheckInDate).Days;

            decimal roomTotal = nights * booking.Room.PricePerNight;

            sb.AppendLine($"- Номер #{booking.Room.RoomNumber} ({booking.Room.Type})");
            sb.AppendLine($"  {nights} ночей x {booking.Room.PricePerNight:N0} = {roomTotal:N0} UAH");

            if (booking.BookingServices != null && booking.BookingServices.Any())
            {
                sb.AppendLine("Послуги:");
                foreach (var bs in booking.BookingServices)
                {
                    sb.AppendLine($"- {bs.Service.Name}: {bs.Service.Price:N0} UAH");
                }
            }

            sb.AppendLine("========================================");
            sb.AppendLine($"ВСЬОГО:           {booking.TotalPrice:N0} UAH");
            sb.AppendLine("========================================");

            if (booking.IsCancelled) sb.AppendLine("СТАТУС: [ СКАСОВАНО ]");
            else if (booking.IsPaid) sb.AppendLine("СТАТУС: [ ОПЛАЧЕНО ]");
            else sb.AppendLine("СТАТУС: [ ОЧІКУЄ ОПЛАТИ ]");

            sb.AppendLine("");
            sb.AppendLine("Дякуємо, що обрали нас!");

            var fileName = $"Receipt_{booking.Id}.txt";
            var fileBytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(fileBytes, "text/plain", fileName);
        }
    }
}
