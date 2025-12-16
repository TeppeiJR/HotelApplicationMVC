using AutoMapper;
using HotelApplication.Data;
using HotelApplication.Models.Dtos.Booking;
using HotelApplication.Models.Entities;
using HotelApplication.Models.ViewModels;
using HotelApplication.Repositories.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelApplication.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IGuestRepository _guestRepository;
        private readonly IMapper _mapper;

        public DashboardController(
            IRoomRepository roomRepository,
            IBookingRepository bookingRepository,
            IGuestRepository guestRepository,
            IMapper mapper)
        {
            _roomRepository = roomRepository;
            _bookingRepository = bookingRepository;
            _guestRepository = guestRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);

            var model = new DashboardViewModel();

            model.TotalRooms = await _roomRepository.GetAll().CountAsync();

            var occupiedCount = await _bookingRepository.GetAll()
                .Where(b => !b.IsCancelled && b.CheckInDate <= today && b.CheckOutDate > today)
                .Select(b => b.RoomId)
                .Distinct()
                .CountAsync();
           
            model.OccupiedRooms = occupiedCount;
            model.AvailableRooms = model.TotalRooms - occupiedCount;

            model.TotalGuests = await _guestRepository.GetAll().CountAsync();

            var bookingsQuery = _bookingRepository.GetAll();

            model.TodayCheckIns = await bookingsQuery
                .CountAsync(b => b.CheckInDate.Date == today && !b.IsCancelled);

            model.TodayCheckOuts = await bookingsQuery
                .CountAsync(b => b.CheckOutDate.Date == today && !b.IsCancelled);

            model.MonthlyRevenue = await bookingsQuery
                .Where(b => b.IsPaid && b.CheckInDate >= monthStart)
                .SumAsync(b => b.TotalPrice);

            var recentBookings = await bookingsQuery
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .Where(b => !b.IsCancelled && b.CheckOutDate >= today)
                .OrderBy(b => b.CheckInDate)
                .Take(5)
                .ToListAsync();

            model.RecentBookings = _mapper.Map<IEnumerable<BookingDto>>(recentBookings);

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
