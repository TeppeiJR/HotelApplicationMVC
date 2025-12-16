using AutoMapper;
using HotelApplication.Models.Dtos.Room;
using HotelApplication.Models.Dtos.Service;
using HotelApplication.Models.Entities;
using HotelApplication.Repositories.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelApplication.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IMapper _mapper;

        public HomeController(IRoomRepository roomRepository, IServiceRepository serviceRepository, IMapper mapper)
        {
            _roomRepository = roomRepository;
            _serviceRepository = serviceRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var rooms = await _roomRepository.GetAll()
                .Where(r => r.Status == RoomStatus.Available)
                .Take(3)
                .ToListAsync();

            var roomDtos = _mapper.Map<IEnumerable<RoomDto>>(rooms);

            return View(roomDtos);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var room = await _roomRepository.FindAsync(id);
            if (room == null) return NotFound();

            var services = await _serviceRepository.GetAll().ToListAsync();
            ViewBag.Services = _mapper.Map<IEnumerable<ServiceDto>>(services);

            var roomDto = _mapper.Map<RoomDto>(room);
            return View(roomDto);
        }
        public async Task<IActionResult> Catalog(string? type, DateTime? checkIn, DateTime? checkOut)
        {
            IEnumerable<Room> rooms;

            if (checkIn.HasValue && checkOut.HasValue)
            {
                if (checkIn >= checkOut || checkIn < DateTime.Today)
                {
                    ModelState.AddModelError("", "Некоректні дати.");
                    rooms = new List<Room>();
                }
                else
                {
                    rooms = await _roomRepository.GetAvailableRoomsAsync(checkIn.Value, checkOut.Value, type);
                }
            }
            else
            {
                var query = _roomRepository.GetAll().Where(r => r.Status != RoomStatus.Maintenance);

                if (!string.IsNullOrEmpty(type) && Enum.TryParse<RoomType>(type, out var typeEnum))
                {
                    query = query.Where(r => r.Type == typeEnum);
                }

                rooms = await query.ToListAsync();
            }

            ViewBag.SelectedType = type;
            ViewBag.CheckIn = checkIn?.ToString("yyyy-MM-dd");
            ViewBag.CheckOut = checkOut?.ToString("yyyy-MM-dd");

            var roomDtos = _mapper.Map<IEnumerable<RoomDto>>(rooms);
            return View(roomDtos);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
