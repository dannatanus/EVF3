using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using ComercializadoraAricaApp.Models;

namespace ComercializadoraAricaApp.Controllers
{
    public class VentasController : Controller
    {
        private readonly string _connectionString;

        public VentasController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // GET: /Ventas (Listado de Ventas con Usuario atribuidor)
        public IActionResult Index()
        {
            List<Venta> ventas = new List<Venta>();

            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT v.id, p.nombre AS producto, u.nombre_usuario AS usuario, 
                           v.cantidad, v.total, v.fecha 
                    FROM ventas v
                    JOIN productos p ON v.id_producto = p.id
                    JOIN usuarios u ON v.id_usuario = u.id
                    ORDER BY v.fecha DESC";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ventas.Add(new Venta
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                NombreProducto = reader["producto"].ToString(),
                                NombreUsuario = reader["usuario"].ToString(),
                                Cantidad = Convert.ToInt32(reader["cantidad"]),
                                Total = Convert.ToDecimal(reader["total"]),
                                Fecha = Convert.ToDateTime(reader["fecha"])
                            });
                        }
                    }
                }
            }

            return View(ventas);
        }

        // GET: /Ventas/Crear
        public IActionResult Crear()
        {
            List<Producto> productos = new List<Producto>();

            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT id, nombre, precio, stock FROM productos WHERE stock > 0";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productos.Add(new Producto
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Nombre = reader["nombre"].ToString(),
                                Precio = Convert.ToDecimal(reader["precio"]),
                                Stock = Convert.ToInt32(reader["stock"])
                            });
                        }
                    }
                }
            }

            ViewBag.Productos = productos;
            return View();
        }

        // POST: /Ventas/Crear
        [HttpPost]
        public IActionResult Crear(int idProducto, int cantidad)
        {
            string nombreUsuarioSesion = HttpContext.Session.GetString("Usuario");

            if (string.IsNullOrEmpty(nombreUsuarioSesion))
            {
                return RedirectToAction("Login", "Usuarios");
            }

            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                // 1. Obtener ID del Usuario actual
                int idUsuario = 0;
                string queryUser = "SELECT id FROM usuarios WHERE nombre_usuario = @user";
                using (MySqlCommand cmdUser = new MySqlCommand(queryUser, conn))
                {
                    cmdUser.Parameters.AddWithValue("@user", nombreUsuarioSesion);
                    var res = cmdUser.ExecuteScalar();
                    if (res != null) idUsuario = Convert.ToInt32(res);
                }

                // 2. Obtener precio y validar stock
                decimal precio = 0;
                int stockActual = 0;
                string queryProd = "SELECT precio, stock FROM productos WHERE id = @id";
                using (MySqlCommand cmdProd = new MySqlCommand(queryProd, conn))
                {
                    cmdProd.Parameters.AddWithValue("@id", idProducto);
                    using (var reader = cmdProd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            precio = Convert.ToDecimal(reader["precio"]);
                            stockActual = Convert.ToInt32(reader["stock"]);
                        }
                    }
                }

                if (cantidad > stockActual)
                {
                    TempData["Error"] = "No hay suficiente stock para realizar la venta.";
                    return RedirectToAction("Crear");
                }

                decimal total = precio * cantidad;

                // 3. Registrar la venta
                string insertVenta = "INSERT INTO ventas (id_producto, id_usuario, cantidad, total) VALUES (@idProd, @idUser, @cant, @total)";
                using (MySqlCommand cmdVenta = new MySqlCommand(insertVenta, conn))
                {
                    cmdVenta.Parameters.AddWithValue("@idProd", idProducto);
                    cmdVenta.Parameters.AddWithValue("@idUser", idUsuario);
                    cmdVenta.Parameters.AddWithValue("@cant", cantidad);
                    cmdVenta.Parameters.AddWithValue("@total", total);
                    cmdVenta.ExecuteNonQuery();
                }

                // 4. Descontar el Stock del Producto
                string updateStock = "UPDATE productos SET stock = stock - @cant WHERE id = @idProd";
                using (MySqlCommand cmdStock = new MySqlCommand(updateStock, conn))
                {
                    cmdStock.Parameters.AddWithValue("@cant", cantidad);
                    cmdStock.Parameters.AddWithValue("@idProd", idProducto);
                    cmdStock.ExecuteNonQuery();
                }

                // 5. Registrar en Historial de Stock
                string insertHistorial = "INSERT INTO historial_stock (id_producto, tipo_movimiento, cantidad, observacion) VALUES (@idProd, 'SALIDA', @cant, 'Venta realizada')";
                using (MySqlCommand cmdHist = new MySqlCommand(insertHistorial, conn))
                {
                    cmdHist.Parameters.AddWithValue("@idProd", idProducto);
                    cmdHist.Parameters.AddWithValue("@cant", cantidad);
                    cmdHist.ExecuteNonQuery();
                }
            }

            return RedirectToAction("Index");
        }
    }
}