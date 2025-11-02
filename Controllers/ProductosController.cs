using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using tl2_tp8_2025_paulaNerea.Models;
using tl2_tp8_2025_paulaNerea.Repositories;

namespace tl2_tp8_2025_paulaNerea.Controllers;

public class ProductosController : Controller
{
    private ProductoRepository productoRepository;
    public ProductosController()
    {
        productoRepository = new ProductoRepository();
    }

    [HttpGet]
    public IActionResult Index()
    {
        List<Producto> productos = productoRepository.GetAll();
        return View(productos);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Producto());
    }

    [HttpPost]
    public IActionResult Create(Producto producto)
    {
        productoRepository.Alta(producto);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Edit(int idProducto)
    {
        List<Producto> productos = productoRepository.GetAll();
        return View(productos.FirstOrDefault(p => p.IdProducto == idProducto));
    }

    [HttpPost]
    public IActionResult Edit(Producto producto)
    {
        productoRepository.ActualizarProducto(producto);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Delete(int idProducto)
    {
        List<Producto> productos = productoRepository.GetAll();
        return View(productos.FirstOrDefault(p => p.IdProducto == idProducto));
    }

    // NO PUEDO LLAMAR A AMBOS "Delete"
    [HttpPost]
    [ActionName("Delete")] // Le dice al routing que responda a la URL /Delete
    public IActionResult DeleteConfirmado(int idProducto)
    {
        productoRepository.Eliminar(idProducto);
        return RedirectToAction("Index");
    }
    


}

