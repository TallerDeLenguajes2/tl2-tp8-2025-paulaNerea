using tl2_tp8_2025_paulaNerea.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace tl2_tp8_2025_paulaNerea.Repositories;

public class ProductoRepository
{
    private string _connectionString = "Data Source=DB/Tienda.db";

    // public void Alta(Producto producto)
    // {
    //     using var conexion = new SqliteConnection(_connectionString);
    //     conexion.Open();

    //     string query = "INSERT INTO Productos (Descripcion, Precio) VALUES (@Descripcion, @Precio)";

    //     using var comando = new SqliteCommand(query, conexion);

    //     comando.Parameters.Add(new SqliteParameter("@Descripcion", producto.Descripcion));
    //     comando.Parameters.Add(new SqliteParameter("@Precio", producto.Precio));

    //     comando.ExecuteNonQuery();
    // }

    public void Alta(Producto producto)
    {
        using var conexion = new SqliteConnection(_connectionString);
        conexion.Open();

        string query = "INSERT INTO Productos (Descripcion, Precio) VALUES (@Descripcion, @Precio)";

        using var comando = new SqliteCommand(query, conexion);

        comando.Parameters.Add(new SqliteParameter("@Descripcion", producto.Descripcion));
        comando.Parameters.Add(new SqliteParameter("@Precio", producto.Precio));

        comando.ExecuteNonQuery();
    }

    // public bool ActualizarProducto(int id, string nueva_descripcion, int nuevo_precio)
    // {
    //     int cant = 0;
    //     using (var conexion = new SqliteConnection(_connectionString))
    //     {
    //         conexion.Open();

    //         string query = "UPDATE Productos SET Descripcion = @Descripcion, Precio = @Precio WHERE idProducto = @id";

    //         using var comando = new SqliteCommand(query, conexion);

    //         comando.Parameters.Add(new SqliteParameter("@Descripcion", nueva_descripcion));
    //         comando.Parameters.Add(new SqliteParameter("@Precio", nuevo_precio));
    //         comando.Parameters.Add(new SqliteParameter("@id", id));

    //         cant = comando.ExecuteNonQuery();
    //     }
    //     return cant > 0;
    // }

    public bool ActualizarProducto(Producto producto)
    {
        int cant = 0;
        using (var conexion = new SqliteConnection(_connectionString))
        {
            conexion.Open();

            string query = "UPDATE Productos SET Descripcion = @Descripcion, Precio = @Precio WHERE idProducto = @id";

            using var comando = new SqliteCommand(query, conexion);

            comando.Parameters.Add(new SqliteParameter("@Descripcion", producto.Descripcion));
            comando.Parameters.Add(new SqliteParameter("@Precio", producto.Precio));
            comando.Parameters.Add(new SqliteParameter("@id", producto.IdProducto));

            cant = comando.ExecuteNonQuery();
        }
        return cant > 0;
    }

    public List<Producto> GetAll()
    {
        var productos = new List<Producto>();

        using (var conexion = new SqliteConnection(_connectionString))
        {
            conexion.Open();

            string query = "SELECT * FROM Productos";

            using var comando = new SqliteCommand(query, conexion);

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                var p = new Producto
                {
                    IdProducto = Convert.ToInt32(lector[0]),
                    Descripcion = lector[1].ToString(),
                    Precio = Convert.ToInt32(lector[2])
                };
                productos.Add(p);
            }
        }
        return productos;
    }

    public Producto GetProducto(int id)
    {
        using (var conexion = new SqliteConnection(_connectionString))
        {
            conexion.Open();

            string query = "SELECT * FROM Productos WHERE idProducto = @id";

            using var comando = new SqliteCommand(query, conexion);
            comando.Parameters.Add(new SqliteParameter("@id", id));

            using var lector = comando.ExecuteReader();
            if (lector.Read())
            {
                var producto = new Producto
                {
                    IdProducto = Convert.ToInt32(lector[0]),
                    Descripcion = lector[1].ToString(),
                    Precio = Convert.ToInt32(lector[2])
                };
                return producto;
            }
        }
        return null;
    }

    public bool Eliminar(int id)
    {
        int cant = 0;
        using (var conexion = new SqliteConnection(_connectionString))
        {
            conexion.Open();

            string query = "DELETE FROM Productos WHERE idProducto = @id";

            using var comando = new SqliteCommand(query, conexion);

            comando.Parameters.Add(new SqliteParameter("@id", id));

            cant = comando.ExecuteNonQuery();
        }
        return cant > 0;
    }
}