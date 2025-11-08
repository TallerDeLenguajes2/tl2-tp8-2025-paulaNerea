using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using tl2_tp8_2025_paulaNerea.Models;
using tl2_tp8_2025_paulaNerea.Repositories;
using tl2_tp8_2025_paulaNerea.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace tl2_tp8_2025_paulaNerea.Controllers;

public class PresupuestosController : Controller
{
    private PresupuestoRepository presupuestoRepository;
    private ProductoRepository productoRepository;
    public PresupuestosController()
    {
        presupuestoRepository = new PresupuestoRepository();
        productoRepository = new ProductoRepository();
    }
    

    [HttpGet]
    public IActionResult AgregarProducto(int idPresupuesto)
    {
        // 1. Obtener los productos para el SelectList
        List<Producto> productos = productoRepository.GetAll();

        // 2. Crear el ViewModel
        AgregarProductoViewModel model = new AgregarProductoViewModel
        {
            IdPresupuesto = idPresupuesto, // Pasamos el ID del presupuesto actual
            // 3. Crear el SelectList
            ListaProductos = new SelectList(productos, "IdProducto", "Descripcion")
        };
        return View(model);
    }

    // ❗ El Método CLAVE para la validación de la cantidad
    // POST: Presupuestos/AgregarProducto
    [HttpPost]
    public IActionResult AgregarProducto(AgregarProductoViewModel model)
    {
        // 1. Chequeo de Seguridad para la Cantidad
        if (!ModelState.IsValid)
        {
            // LÓGICA CRÍTICA DE RECARGA: Si falla la validación,
            // debemos recargar el SelectList porque se pierde en el POST.
            var productos = productoRepository.GetAll();
            model.ListaProductos = new SelectList(productos, "IdProducto", "Descripcion");
            // Devolvemos el modelo con los errores y el dropdown recargado
            return View(model);
        }

        // 2. Si es VÁLIDO: Llamamos al repositorio para guardar la relación
        presupuestoRepository.AddDetalle(model.IdPresupuesto, model.IdProducto, model.Cantidad);

        // 3. Redirigimos al detalle del presupuesto
        return RedirectToAction(nameof(Details), new { idPresupuesto = model.IdPresupuesto });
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

