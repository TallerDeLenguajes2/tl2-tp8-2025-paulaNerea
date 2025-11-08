using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using tl2_tp8_2025_paulaNerea.Models;
using tl2_tp8_2025_paulaNerea.Repositories;
using tl2_tp8_2025_paulaNerea.ViewModels;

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
        return View(new ProductoViewModel());
    }

    [HttpPost]
    public IActionResult Create(ProductoViewModel productoVM)
    {
        // 1. CHEQUEO DE SEGURIDAD DEL SERVIDOR
        if (!ModelState.IsValid)
        {
            return View(productoVM);
        }

        // 2. SI ES VÁLIDO
        var producto = new Producto
        {
            Descripcion = productoVM.Descripcion,
            Precio = productoVM.Precio
        };

        // 3. LLAMADA AL REPO   
        productoRepository.Alta(producto);
        
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Edit(int idProducto)
    {
        List<Producto> productos = productoRepository.GetAll();
        Producto producto = productos.FirstOrDefault(p => p.IdProducto == idProducto);

        var productoVM = new ProductoViewModel
        {
            IdProducto = producto.IdProducto,
            Descripcion = producto.Descripcion,
            Precio = producto.Precio
        };

        return View(productoVM);
    }

    [HttpPost]
    // public IActionResult Edit(int id, ProductoViewModel productoVM) CONSULTAR!!
    public IActionResult Edit(ProductoViewModel productoVM)
    {
        // 1. CHEQUEO DE SEGURIDAD DEL SERVIDOR
        if (!ModelState.IsValid)
        {
            return View(productoVM);
        }

        // 2. Mapeo Manual de VM a Modelo de Dominio
        var producto = new Producto
        {
            IdProducto = productoVM.IdProducto,
            Descripcion = productoVM.Descripcion,
            Precio = productoVM.Precio
        };

        // 3. Llamada al Repositorio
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

