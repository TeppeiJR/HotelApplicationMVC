using AutoMapper;
using HotelApplication.Data;
using HotelApplication.Models.Dtos.Guest;
using HotelApplication.Models.Entities;
using HotelApplication.Repositories.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelApplication.Controllers
{
    [Authorize(Roles = "Admin")]
    public class GuestsController : Controller
    {
        private readonly IGuestRepository _repository;
        private readonly IMapper _mapper;

        public GuestsController(IGuestRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(string? searchEmail)
        {
            IEnumerable<Guest> guests;

            if (!string.IsNullOrWhiteSpace(searchEmail))
            {
                guests = await _repository.SearchByMailPartAsync(searchEmail.Trim());

                ViewBag.CurrentSearchEmail = searchEmail;
            }
            else
            {
                guests = await _repository.GetAll().ToListAsync();
            }

            var guestDtos = _mapper.Map<IEnumerable<GuestDto>>(guests);
            return View(guestDtos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GuestCreateDto guestDto)
        {
            var existingGuest = await _repository.FindByEmailAsync(guestDto.Email);
            if (existingGuest != null)
            {
                ModelState.AddModelError("Email", $"Гість з поштою {guestDto.Email} вже існує.");
            }

            if (!ModelState.IsValid) return View(guestDto);

            var guest = _mapper.Map<Guest>(guestDto);
            await _repository.AddAsync(guest);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var guest = await _repository.FindAsync(id);
            if (guest == null) return NotFound();

            var dto = _mapper.Map<GuestCreateDto>(guest);
            ViewBag.GuestId = id;
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GuestCreateDto guestDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.GuestId = id;
                return View(guestDto);
            }

            var guestToUpdate = await _repository.FindAsync(id);
            if (guestToUpdate == null) return NotFound();

            if (guestToUpdate.Email != guestDto.Email)
            {
                var duplicateGuest = await _repository.FindByEmailAsync(guestDto.Email);
                if (duplicateGuest != null)
                {
                    ModelState.AddModelError("Email", $"Гість з поштою {guestDto.Email} вже існує.");
                    ViewBag.GuestId = id;
                    return View(guestDto);
                }
            }

            _mapper.Map(guestDto, guestToUpdate);
            await _repository.UpdateAsync(guestToUpdate);

            return RedirectToAction(nameof(Index));
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isGuestActive = await _repository.HasActiveBookingsAsync(id);
            if (isGuestActive)
            {
                TempData["Error"] = "Неможливо видалити: цей гість зараз проживає в готелі!";
                return RedirectToAction(nameof(Index));
            }

            var guest = await _repository.FindAsync(id);
            if (guest != null)
            {
                try
                {
                    await _repository.DeleteAsync(guest);
                    TempData["Success"] = "Гостя успішно видалено!";
                }
                catch (Exception)
                {
                    TempData["Error"] = "Не можна видалити картку гостя, оскільки вона є в архіві бронювань.";
                    return RedirectToAction(nameof(Index));
                }
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> GetDetailsPartial(int id)
        {
            var guest = await _repository.FindAsync(id);
            if (guest == null) return NotFound();

            var guestDto = _mapper.Map<GuestDto>(guest);

            return PartialView("_GuestDetailsModal", guestDto);
        }

        [HttpGet]
        public async Task<IActionResult> GetDeletePartial(int id)
        {
            var guest = await _repository.FindAsync(id);
            if (guest == null) return NotFound();

            var guestDto = _mapper.Map<GuestDto>(guest);

            return PartialView("_GuestDeleteModal", guestDto);
        }
    }
}
