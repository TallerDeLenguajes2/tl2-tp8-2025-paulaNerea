using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using tl2_tp8_2025_paulaNerea.Models;
using tl2_tp8_2025_paulaNerea.Repositories;

namespace tl2_tp8_2025_paulaNerea.Controllers;

public class PresupuestosController : Controller
{
    private PresupuestoRepository presupuestoRepository;
    public PresupuestosController()
    {
        presupuestoRepository = new PresupuestoRepository();
    }


    [HttpGet]
    public IActionResult Index()
    {
        List<Presupuesto> presupuestos = presupuestoRepository.GetAll();
        return View(presupuestos);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Presupuesto());
    }

    [HttpPost]
    public IActionResult Create(Presupuesto presupuesto)
    {
        presupuesto.Detalle = [];
        presupuestoRepository.Alta(presupuesto);

        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Details(int idPresupuesto)
    {
        Presupuesto buscado = presupuestoRepository.GetPresupuesto(idPresupuesto);
        return View(buscado);
    }

    [HttpGet]
    public IActionResult Edit(int idPresupuesto)
    {
        Presupuesto buscado = presupuestoRepository.GetPresupuesto(idPresupuesto);
        return View(buscado);
    }

    public IActionResult Edit(Presupuesto presupuesto)
    {
        presupuestoRepository.ActualizarPresupuesto(presupuesto);
        return RedirectToAction("Index");
    }    

    [HttpGet]
    public IActionResult Delete(int idPresupuesto)
    {
        Presupuesto buscado = presupuestoRepository.GetPresupuesto(idPresupuesto);
        return View(buscado);
    }

    [HttpPost]
    [ActionName("Delete")] 
    public IActionResult DeleteConfirmado(int idPresupuesto)
    {
        presupuestoRepository.Eliminar(idPresupuesto);
        return RedirectToAction("Index");
    }

    


    
    

}

