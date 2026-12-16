using ClubDeportivo.Web.DTOs;
using ClubDeportivo.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClubDeportivo.Web.Controllers;

public class CuotasController : Controller
{
    private readonly CuotaService _cuotas;
    private readonly SocioService _socios;

    public CuotasController(CuotaService cuotas, SocioService socios)
    {
        _cuotas = cuotas;
        _socios = socios;
    }

    private async Task CargarListasAsync()
    {
        ViewBag.Socios = await _socios.ListarAsync();
        ViewBag.Cuotas = await _cuotas.ListarAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        await CargarListasAsync();
        return View(new CuotaCrearDto());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CuotaCrearDto dto)
    {
        if (ModelState.IsValid)
        {
            var r = await _cuotas.RegistrarAsync(dto);
            if (r.Exito)
            {
                TempData["Ok"] = r.Mensaje;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, r.Mensaje);
        }
        await CargarListasAsync();
        return View(dto);
    }
}