using Microsoft.AspNetCore.Mvc;
using WebAppDemo.Services;

namespace WebAppDemo.Controllers
{
    public class MonHocController : Controller
    {
        private readonly IMonHocService _monHocService;

        public MonHocController(IMonHocService monHocService)
        {
            _monHocService = monHocService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
                var monHocs = await _monHocService.GetAllMonHocAsync();
                return View(monHocs);

        }
    }
}
