using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TareasEnMemoria.Data;
using TareasEnMemoria.Models;

namespace TareasEnMemoria.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        var tareas = TareaRepositorio.ObtenerTodas();
        return View(tareas);
    }

    [HttpPost]
    public IActionResult Agregar(string nombre)
    {
        if (!string.IsNullOrWhiteSpace(nombre))
            TareaRepositorio.Agregar(nombre);
        return RedirectToAction("Index");
    }

    public IActionResult Eliminar(int id)
    {
        TareaRepositorio.Eliminar(id);
        return RedirectToAction("Index");
    }

    public IActionResult CambiarEstado(int id)
    {
        TareaRepositorio.CambiarEstado(id);
        return RedirectToAction("Index");            
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
