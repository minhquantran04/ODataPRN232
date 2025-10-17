using System.Text.Json;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SharedLibrary.Services;

namespace JobMVC.Controllers
{
    public abstract class BaseMvcController<TGet, TCreate, TUpdate>(
        IBaseApiService<TGet, TCreate, TUpdate> baseApiService,
        IMapper mapper) : Controller
    {
        protected readonly IBaseApiService<TGet, TCreate, TUpdate> _baseApiService = baseApiService;
        protected readonly IMapper _mapper = mapper;

        public async Task<IActionResult> Index()
        {
            var items = await _baseApiService.GetAllAsync();
            return View(items);
        }

        public async Task<IActionResult> Details(int id)
        {
            var item = await _baseApiService.GetByIdAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TCreate createDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createDto);
            }

            try
            {
                await _baseApiService.CreateAsync(createDto);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                try
                {
                    var errorDict = JsonSerializer.Deserialize<Dictionary<string, string>>(e.Message);
                    if (errorDict != null)
                    {
                        AddErrorDictToModelState(ModelState, errorDict);
                    }
                    return View(createDto);
                }
                catch
                {
                    TempData["Error"] = e.Message;
                    return RedirectToAction(nameof(Index));
                }
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _baseApiService.GetByIdAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            ViewData["Id"] = id;
            var updateDto = _mapper.Map<TUpdate>(item);
            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TUpdate updateDto)
        {
            if (!ModelState.IsValid)
            {
                return View(updateDto);
            }

            try
            {
                await _baseApiService.UpdateAsync(id, updateDto);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                try
                {
                    var errorDict = JsonSerializer.Deserialize<Dictionary<string, string>>(e.Message);
                    if (errorDict != null)
                    {
                        AddErrorDictToModelState(ModelState, errorDict);
                    }
                    ViewData["Id"] = id;
                    return View(updateDto);
                }
                catch
                {
                    TempData["Error"] = e.Message;
                    return RedirectToAction(nameof(Index));
                }
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _baseApiService.GetByIdAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _baseApiService.DeleteAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                TempData["Error"] = e.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        private void AddErrorDictToModelState(ModelStateDictionary modelState, Dictionary<string, string> errorDict)
        {
            foreach (var error in errorDict)
            {
                modelState.AddModelError(error.Key, error.Value);
            }
        }
    }
}
