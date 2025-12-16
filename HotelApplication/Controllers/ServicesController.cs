using AutoMapper;
using HotelApplication.Models.Dtos.Service;
using HotelApplication.Models.Entities;
using HotelApplication.Repositories.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelApplication.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ServicesController : Controller
    {
        private readonly IServiceRepository _repository;
        private readonly IMapper _mapper;

        public ServicesController(IServiceRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var services = await _repository.GetAll().ToListAsync();
            var dtos = _mapper.Map<IEnumerable<ServiceDto>>(services);
            return View(dtos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceCreateDto serviceDto)
        {
            if (!ModelState.IsValid) return View(serviceDto);

            var service = _mapper.Map<Service>(serviceDto);
            await _repository.AddAsync(service);

            TempData["Success"] = "Послугу успішно створено!";
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Edit(int id)
        {
            var service = await _repository.FindAsync(id);
            if (service == null) return NotFound();

            var dto = _mapper.Map<ServiceCreateDto>(service);
            ViewBag.ServiceId = id;
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ServiceCreateDto serviceDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ServiceId = id;
                return View(serviceDto);
            }

            var service = await _repository.FindAsync(id);
            if (service == null) return NotFound();

            _mapper.Map(serviceDto, service);
            await _repository.UpdateAsync(service);

            TempData["Success"] = "Послугу оновлено!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetDeletePartial(int id)
        {
            var service = await _repository.FindAsync(id);
            if (service == null) return NotFound();
            var serviceDto = _mapper.Map<ServiceDto>(service);
            return PartialView("_ServiceDeleteModal", serviceDto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var service = await _repository.FindAsync(id);
            if (service != null)
            {
                try
                {
                    await _repository.DeleteAsync(service);
                    TempData["Success"] = "Послугу успішно видалено!";
                }
                catch (Exception)
                {
                    TempData["Error"] = "Не можна видалити цю послугу, бо вона використовується в бронюваннях.";
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
