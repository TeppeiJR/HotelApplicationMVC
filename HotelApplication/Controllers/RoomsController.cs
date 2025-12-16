using AutoMapper;
using HotelApplication.Data;
using HotelApplication.Models.Dtos.Room;
using HotelApplication.Models.Entities;
using HotelApplication.Repositories.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HotelApplication.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoomsController : Controller
    {
        private readonly IRoomRepository _repository;
        private readonly IMapper _mapper;

        public RoomsController(IRoomRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        private void LoadSelections()
        {
            ViewBag.RoomTypes = Enum.GetNames(typeof(RoomType));
            ViewBag.RoomStatuses = Enum.GetNames(typeof(RoomStatus));
        }

        public async Task<IActionResult> Index(
     string? searchType,
     string? searchStatus,
     decimal? minPrice,
     decimal? maxPrice)
        {
            var query = _repository.GetAll();

            if (!string.IsNullOrEmpty(searchType) && Enum.TryParse<RoomType>(searchType, out var typeEnum))
            {
                query = query.Where(r => r.Type == typeEnum);
            }

            if (!string.IsNullOrEmpty(searchStatus) && Enum.TryParse<RoomStatus>(searchStatus, out var statusEnum))
            {
                query = query.Where(r => r.Status == statusEnum);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(r => r.PricePerNight >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(r => r.PricePerNight <= maxPrice.Value);
            }

            var rooms = await query.ToListAsync();

            ViewBag.CurrentType = searchType;
            ViewBag.CurrentStatus = searchStatus;
            ViewBag.CurrentMinPrice = minPrice;
            ViewBag.CurrentMaxPrice = maxPrice;

            ViewBag.RoomTypes = Enum.GetNames(typeof(RoomType));
            ViewBag.RoomStatuses = Enum.GetNames(typeof(RoomStatus));

            var roomDtos = _mapper.Map<IEnumerable<RoomDto>>(rooms);
            return View(roomDtos);
        }

        public async Task<IActionResult> Details(int id)
        {
            var room = await _repository.FindAsync(id);
            if (room == null) return NotFound();

            var roomDto = _mapper.Map<RoomDto>(room);
            return View(roomDto);
        }
        public IActionResult Create()
        {
            LoadSelections();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoomCreateDto roomDto)
        {
            var existingRoom = await _repository.GetByNumberAsync(roomDto.RoomNumber);
            if (existingRoom != null)
            {
                ModelState.AddModelError("RoomNumber", $"Кімната з номером {roomDto.RoomNumber} вже існує.");
            }

            if (!ModelState.IsValid)
            {
                LoadSelections();
                return View(roomDto);
            }

            var room = _mapper.Map<Room>(roomDto);

            if (roomDto.ImageFile != null)
            {
                room.Image = await SaveImageAsync(roomDto.ImageFile);
            }

            await _repository.AddAsync(room);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var room = await _repository.FindAsync(id);
            if (room == null) return NotFound();

            var dto = _mapper.Map<RoomCreateDto>(room);

            ViewBag.RoomId = id;

            LoadSelections();

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RoomCreateDto roomDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.RoomId = id;
                LoadSelections();
                return View(roomDto);
            }

            var roomToUpdate = await _repository.FindAsync(id);
            if (roomToUpdate == null) return NotFound();

            if (roomToUpdate.RoomNumber != roomDto.RoomNumber)
            {
                var duplicateRoom = await _repository.GetByNumberAsync(roomDto.RoomNumber);
                if (duplicateRoom != null)
                {
                    ModelState.AddModelError("RoomNumber", $"Кімната з номером {roomDto.RoomNumber} вже існує.");
                    ViewBag.RoomId = id;
                    LoadSelections();
                    return View(roomDto);
                }
            }

            if (roomDto.ImageFile != null)
            {
                roomToUpdate.Image = await SaveImageAsync(roomDto.ImageFile);
            }

            _mapper.Map(roomDto, roomToUpdate);

            await _repository.UpdateAsync(roomToUpdate);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var room = await _repository.FindAsync(id);
            if (room != null)
            {
                try
                {
                    await _repository.DeleteAsync(room);
                    TempData["Success"] = "Кімнату успішно видалено!";
                }
                catch (Exception)
                {
                    TempData["Error"] = "Не можна видалити цю кімнату, оскільки до неї прив'язані бронювання.";
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<string?> SaveImageAsync(IFormFile imageFile)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension)) return null;

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "rooms");

            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            return $"/images/rooms/{uniqueFileName}";
        }

        [HttpGet]
        public async Task<IActionResult> GetDeletePartial(int id)
        {
            var room = await _repository.FindAsync(id);
            if (room == null) return NotFound();

            var roomDto = _mapper.Map<RoomDto>(room);
            return PartialView("_RoomDeleteModal", roomDto);
        }
    }
}
