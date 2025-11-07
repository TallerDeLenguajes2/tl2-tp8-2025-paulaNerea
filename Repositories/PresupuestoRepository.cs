using tl2_tp8_2025_paulaNerea.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace tl2_tp8_2025_paulaNerea.Repositories;

public class PresupuestoRepository
{
    private string _connectionString = "Data Source=DB/Tienda.db";

    // SOLO HACE ALTA EN LA TABLA Presupeusto Y NO EN PRESUPUESTOSDETALLE
    // public bool Alta(Presupuesto presupuesto)
    // {
    //     int cant = 0;
    //     using (var conexion = new SqliteConnection(_connectionString))
    //     {
    //         conexion.Open();

    //         string query = "INSERT INTO Presupuestos (NombreDestinatario, FechaCreacion) VALUES (@NombreDestinatario, @FechaCreacion)";

    //         using var comando = new SqliteCommand(query, conexion);

    //         comando.Parameters.Add(new SqliteParameter("@NombreDestinatario", presupuesto.NombreDestinatario));
    //         comando.Parameters.Add(new SqliteParameter("@FechaCreacion", presupuesto.FechaCreacion));

    //         cant = comando.ExecuteNonQuery();
    //     }
    //     return cant > 0;
    // }

    public bool Alta(Presupuesto presupuesto)
    {

        using var conexion = new SqliteConnection(_connectionString);
        conexion.Open();

        // Alta en Presupuesto
        string queryPresu = "INSERT INTO Presupuestos (NombreDestinatario, FechaCreacion) VALUES (@NombreDestinatario, @FechaCreacion); SELECT last_insert_rowid(); ";

        using var comandoPresu = new SqliteCommand(queryPresu, conexion);

        comandoPresu.Parameters.Add(new SqliteParameter("@NombreDestinatario", presupuesto.NombreDestinatario));
        comandoPresu.Parameters.Add(new SqliteParameter("@FechaCreacion", presupuesto.FechaCreacion));

        //  Ejecuto INSERT y Obtengo el Id del Presupuesto insertado - no hace falta ExecuteNonQuery() si ya uso ExecuteScalar()
        int idPresupuesto = (int)(long)comandoPresu.ExecuteScalar(); //SELECT last_insert_rowid() devuelve un long

        // Alta en PresupuestosDetalle
        foreach (var item in presupuesto.Detalle)
        {
            string queryDetalle = "INSERT INTO PresupuestosDetalle (idPresupuesto, idProducto, Cantidad) VALUES (@idPresupuesto, @idProducto, @Cantidad)";
            using var comandoDetalle = new SqliteCommand(queryDetalle, conexion);

            comandoDetalle.Parameters.Add(new SqliteParameter("@idPresupuesto", idPresupuesto));
            comandoDetalle.Parameters.Add(new SqliteParameter("@idProducto", item.Producto.IdProducto));
            comandoDetalle.Parameters.Add(new SqliteParameter("@Cantidad", item.Cantidad));
            comandoDetalle.ExecuteNonQuery();
        }

        // Controlo si se INSERTO UN PRESUPUESTO
        return idPresupuesto > 0;
    }

    public bool ActualizarPresupuesto(Presupuesto presupuesto)
    {
        using var conexion = new SqliteConnection(_connectionString);
        conexion.Open();

        string queryPresu = "UPDATE Presupuestos SET NombreDestinatario = @NombreDestinatario, FechaCreacion = @FechaCreacion WHERE idPresupuesto = @id";

        using var comandoPresu = new SqliteCommand(queryPresu, conexion);

        comandoPresu.Parameters.Add(new SqliteParameter("@NombreDestinatario", presupuesto.NombreDestinatario));
        comandoPresu.Parameters.Add(new SqliteParameter("@FechaCreacion", presupuesto.FechaCreacion));
        comandoPresu.Parameters.Add(new SqliteParameter("@id", presupuesto.IdPresupuesto));

        int cant = comandoPresu.ExecuteNonQuery();

        return cant > 0;
    }

    public List<Presupuesto> GetAll()
    {
        var presupuestos = new List<Presupuesto>();

        using (var conexion = new SqliteConnection(_connectionString))
        {
            conexion.Open();

            string query = "SELECT * FROM Presupuestos";

            using var comando = new SqliteCommand(query, conexion);

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                string fechaText = lector[2].ToString();
                DateTime fecha = DateTime.Parse(fechaText);
                var p = new Presupuesto
                {
                    IdPresupuesto = Convert.ToInt32(lector[0]),
                    NombreDestinatario = lector[1].ToString(),
                    FechaCreacion = fecha,
                    Detalle = GetDetalles(Convert.ToInt32(lector[0]))
                };
                presupuestos.Add(p);
            }
        }
        return presupuestos;
    }

    // Creo un metodo extra para obtener de la BD los detalles
    public List<PresupuestoDetalle> GetDetalles(int id)
    {
        var detalle = new List<PresupuestoDetalle>();
        ProductoRepository productoRepository = new ProductoRepository();

        using (var conexion = new SqliteConnection(_connectionString))
        {
            conexion.Open();

            string query = "SELECT idProducto, Cantidad FROM PresupuestosDetalle WHERE idPresupuesto = @id";

            using var comando = new SqliteCommand(query, conexion);
            comando.Parameters.Add(new SqliteParameter("@id", id));

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                var item = new PresupuestoDetalle
                {
                    Producto = productoRepository.GetProducto(Convert.ToInt32(lector[0])),
                    Cantidad = Convert.ToInt32(lector[1])
                };
                detalle.Add(item);
            }
        }
        return detalle;
    }

    public Presupuesto GetPresupuesto(int id)
    {
        using (var conexion = new SqliteConnection(_connectionString))
        {
            conexion.Open();

            string query = "SELECT * FROM Presupuestos WHERE idPresupuesto = @id";

            using var comando = new SqliteCommand(query, conexion);
            comando.Parameters.Add(new SqliteParameter("@id", id));

            using var lector = comando.ExecuteReader();
            if (lector.Read())
            {
                string fechaText = lector[2].ToString();
                DateTime fecha = DateTime.Parse(fechaText);
                var p = new Presupuesto
                {
                    IdPresupuesto = Convert.ToInt32(lector[0]),
                    NombreDestinatario = lector[1].ToString(),
                    FechaCreacion = fecha,
                    Detalle = GetDetalles(Convert.ToInt32(lector[0]))
                };
                return p;
            }
        }
        return null;
    }

    public bool AddProducto(int idPresupuesto, int idProducto, int cantidad)
    {
        Presupuesto presupuesto = GetPresupuesto(idPresupuesto);

        ProductoRepository productoRepository = new ProductoRepository();
        Producto producto = productoRepository.GetProducto(idProducto);

        if (presupuesto != null && producto != null)
        {

            using var conexion = new SqliteConnection(_connectionString);
            conexion.Open();

            string query = "INSERT INTO PresupuestosDetalle (idPresupuesto, idProducto, Cantidad) VALUES (@idPresupuesto, @idProducto, @Cantidad)";

            using var comando = new SqliteCommand(query, conexion);

            comando.Parameters.Add(new SqliteParameter("@idPresupuesto", idPresupuesto));
            comando.Parameters.Add(new SqliteParameter("@idProducto", idProducto));
            comando.Parameters.Add(new SqliteParameter("@Cantidad", cantidad));

            comando.ExecuteNonQuery();

            presupuesto.Detalle.Add(new PresupuestoDetalle(producto, cantidad));

            // faltan controles 
            return true;
        }

        return false;
    }
    
    public bool Eliminar(int id)
    {
        using var conexion = new SqliteConnection(_connectionString);
        conexion.Open();

        // Elimino 1ero en la tabla PresupuestosDetalle los registros que referencian al presupuesto a borrar
        string queryDetalle = "DELETE FROM PresupuestosDetalle  WHERE idPresupuesto = @id";
        using var comandoDetalle = new SqliteCommand(queryDetalle, conexion);
        comandoDetalle.Parameters.Add(new SqliteParameter("@id", id));
        comandoDetalle.ExecuteNonQuery();

        // Elimino en la tabla Presupuesto
        int filasPresu = 0;

        string queryPresu = "DELETE FROM Presupuestos WHERE idPresupuesto = @id";
        using var comandoPresu = new SqliteCommand(queryPresu, conexion);
        comandoPresu.Parameters.Add(new SqliteParameter("@id", id));
        filasPresu = comandoPresu.ExecuteNonQuery();

        return filasPresu > 0;
    }
}