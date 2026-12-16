using ClubDeportivo.Web.DTOs;
using ClubDeportivo.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClubDeportivo.Web.Controllers;

public class SociosController : Controller
{
    private readonly SocioService _socios;
    public SociosController(SocioService socios) => _socios = socios;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.Socios = await _socios.ListarAsync();
        return View(new SocioCrearDto());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(SocioCrearDto dto)
    {
        if (ModelState.IsValid)
        {
            var r = await _socios.RegistrarAsync(dto);
            if (r.Exito)
            {
                TempData["Ok"] = r.Mensaje;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, r.Mensaje);   // rechazo (RN-02)
        }
        ViewBag.Socios = await _socios.ListarAsync();
        return View(dto);
    }
}