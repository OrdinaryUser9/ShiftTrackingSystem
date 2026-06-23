using Microsoft.AspNetCore.Mvc;
using WebUI.Services.Interfaces;

public class ShiftsController : Controller
{
    private readonly IShiftService _service;

    public ShiftsController(IShiftService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var shifts = await _service.GetAllAsync();

        return View(shifts);
    }
}