using ClubDeportivo.Web.DTOs;
using ClubDeportivo.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClubDeportivo.Web.Controllers;

public class PagosController : Controller
{
    private readonly PagoService _pagos;
    private readonly CuotaService _cuotas;

    public PagosController(PagoService pagos, CuotaService cuotas)
    {
        _pagos = pagos;
        _cuotas = cuotas;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.Cuotas = await _cuotas.ListarAsync();
        return View(new PagoCrearDto());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(PagoCrearDto dto)
    {
        if (ModelState.IsValid)
        {
            var r = await _pagos.RegistrarAsync(dto);
            if (r.Exito)
            {
                TempData["Ok"] = r.Mensaje;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, r.Mensaje);   // "La cuota ya fue pagada."
        }
        ViewBag.Cuotas = await _cuotas.ListarAsync();
        return View(dto);
    }
}