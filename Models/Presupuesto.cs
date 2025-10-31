namespace tl2_tp7_2025_paulaNerea.Models;

public class Presupuesto
{
    private int idPresupuesto;
    private string nombreDestinatario;
    private DateTime fechaCreacion;
    private List<PresupuestoDetalle> detalle;

    public int IdPresupuesto { get => idPresupuesto; set => idPresupuesto = value; }
    public string NombreDestinatario { get => nombreDestinatario; set => nombreDestinatario = value; }
    public DateTime FechaCreacion { get => fechaCreacion; set => fechaCreacion = value; }
    public List<PresupuestoDetalle> Detalle { get => detalle; set => detalle = value; }

    public Presupuesto(int idPresupuesto, string nombreDestinatario, DateTime fechaCreacion, List<PresupuestoDetalle> detalle)
    {
        this.idPresupuesto = idPresupuesto;
        this.nombreDestinatario = nombreDestinatario;
        this.fechaCreacion = fechaCreacion;
        this.detalle = detalle;
    }

    public Presupuesto()
    {
    }

    public int MontoPresupuesto()
    {
        int monto = 0;
        foreach (var item in Detalle)
        {
            monto += item.Cantidad * item.Producto.Precio;
        }
        return monto;
    }

    public double MontoPresupuestoConIva()
    {
        float monto = MontoPresupuesto();
        return monto * 0.21;
    }

    public int CantidadProductos()
    {
        int total = 0;
        foreach (var item in Detalle)
        {
            total += item.Cantidad;
        }
        return total;
    } 

}