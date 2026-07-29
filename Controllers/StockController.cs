using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using ComercializadoraAricaApp.Models;

namespace ComercializadoraAricaApp.Controllers
{
    public class StockController : Controller
    {
        private readonly ConexionBD _conexionBD;

        public StockController(IConfiguration configuration)
        {
            _conexionBD = new ConexionBD(configuration);
        }

        // GET: /Stock/Index
        public IActionResult Index()
        {
            List<HistorialStock> historial = new List<HistorialStock>();

            using (var conexion = _conexionBD.ObtenerConexion())
            {
                // Usamos los nombres reales de tu tabla MySQL: cantidad_ingresada, fecha_hora, tipo
                string query = @"SELECT h.id, h.id_producto, p.nombre AS producto, 
                                        h.tipo, h.cantidad_ingresada, h.fecha_hora, h.observacion
                                 FROM historial_stock h
                                 INNER JOIN productos p ON h.id_producto = p.id
                                 ORDER BY h.fecha_hora DESC";

                using (var cmd = new MySqlCommand(query, conexion))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            historial.Add(new HistorialStock
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                IdProducto = Convert.ToInt32(reader["id_producto"]),
                                NombreProducto = reader["producto"].ToString(),
                                TipoMovimiento = reader["tipo"].ToString() ?? "ENTRADA",
                                Cantidad = Convert.ToInt32(reader["cantidad_ingresada"]),
                                Fecha = Convert.ToDateTime(reader["fecha_hora"]),
                                Observacion = reader["observacion"] != DBNull.Value ? reader["observacion"].ToString() : "-"
                            });
                        }
                    }
                }
            }

            return View(historial);
        }

        // GET: /Stock/Registrar
        public IActionResult Registrar()
        {
            ViewBag.Productos = ObtenerProductos();
            return View();
        }

        // POST: /Stock/Registrar
        [HttpPost]
        public IActionResult Registrar(HistorialStock movimiento)
        {
            if (movimiento.Cantidad <= 0)
            {
                ModelState.AddModelError("", "La cantidad debe ser mayor a 0.");
                ViewBag.Productos = ObtenerProductos();
                return View(movimiento);
            }

            using (var conexion = _conexionBD.ObtenerConexion())
            {
                using (var transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        // 1. Actualizar el stock en la tabla productos
                        string queryUpdate = movimiento.TipoMovimiento == "ENTRADA"
                            ? "UPDATE productos SET stock = stock + @cantidad WHERE id = @id_producto"
                            : "UPDATE productos SET stock = stock - @cantidad WHERE id = @id_producto AND stock >= @cantidad";

                        using (var cmdUpdate = new MySqlCommand(queryUpdate, conexion, transaccion))
                        {
                            cmdUpdate.Parameters.AddWithValue("@cantidad", movimiento.Cantidad);
                            cmdUpdate.Parameters.AddWithValue("@id_producto", movimiento.IdProducto);
                            int filasAfectadas = cmdUpdate.ExecuteNonQuery();

                            if (filasAfectadas == 0 && movimiento.TipoMovimiento == "SALIDA")
                            {
                                throw new Exception("No hay suficiente stock disponible para realizar esta salida.");
                            }
                        }

                        // 2. Insertar en historial_stock usando tus nombres de columna reales
                        string queryInsert = @"INSERT INTO historial_stock (id_producto, tipo, cantidad_ingresada, fecha_hora, observacion) 
                                              VALUES (@id_producto, @tipo, @cantidad, NOW(), @obs)";

                        using (var cmdInsert = new MySqlCommand(queryInsert, conexion, transaccion))
                        {
                            cmdInsert.Parameters.AddWithValue("@id_producto", movimiento.IdProducto);
                            cmdInsert.Parameters.AddWithValue("@tipo", movimiento.TipoMovimiento);
                            cmdInsert.Parameters.AddWithValue("@cantidad", movimiento.Cantidad);
                            cmdInsert.Parameters.AddWithValue("@obs", movimiento.Observacion ?? (object)DBNull.Value);
                            cmdInsert.ExecuteNonQuery();
                        }

                        transaccion.Commit();
                        return RedirectToAction(nameof(Index));
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        ModelState.AddModelError("", $"Error al procesar la operación: {ex.Message}");
                    }
                }
            }

            ViewBag.Productos = ObtenerProductos();
            return View(movimiento);
        }

        private List<Producto> ObtenerProductos()
        {
            List<Producto> lista = new List<Producto>();
            using (var conexion = _conexionBD.ObtenerConexion())
            {
                string query = "SELECT id, nombre, stock FROM productos";
                using (var cmd = new MySqlCommand(query, conexion))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Producto
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Nombre = reader["nombre"].ToString() ?? "",
                                Stock = Convert.ToInt32(reader["stock"])
                            });
                        }
                    }
                }
            }
            return lista;
        }
    }
}