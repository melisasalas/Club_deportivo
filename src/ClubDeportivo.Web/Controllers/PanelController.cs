using ClubDeportivo.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClubDeportivo.Web.Controllers;

public class PanelController : Controller
{
    private readonly CobroService _cobro;
    public PanelController(CobroService cobro) => _cobro = cobro;

    // H4: saldo derivado desde la vista SQL
    public async Task<IActionResult> Index()
    {
        ViewBag.Saldos = await _cobro.ObtenerSaldoSociosAsync();
        ViewBag.Detalle = await _cobro.ObtenerCuotasVencidasImpagasAsync();
        return View();
    }
}