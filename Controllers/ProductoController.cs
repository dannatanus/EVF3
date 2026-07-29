using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using ComercializadoraAricaApp.Models;

namespace ComercializadoraAricaApp.Controllers
{
    public class ProductoController : Controller
    {
        private readonly ConexionBD _conexionBD;

        public ProductoController(IConfiguration configuration)
        {
            _conexionBD = new ConexionBD(configuration);
        }

        // GET: /Producto/Index (Listar productos)
        public IActionResult Index()
        {
            List<Producto> lista = new List<Producto>();

            using (var conexion = _conexionBD.ObtenerConexion())
            {
                string query = @"SELECT p.id, p.nombre, p.id_categoria, c.nombre AS categoria, p.stock, p.precio 
                                FROM productos p 
                                INNER JOIN categorias c ON p.id_categoria = c.id";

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
                                IdCategoria = Convert.ToInt32(reader["id_categoria"]),
                                NombreCategoria = reader["categoria"].ToString(),
                                Stock = Convert.ToInt32(reader["stock"]),
                                Precio = Convert.ToDecimal(reader["precio"])
                            });
                        }
                    }
                }
            }

            return View(lista);
        }

        // GET: /Producto/Crear
        public IActionResult Crear()
        {
            ViewBag.Categorias = ObtenerCategorias();
            return View();
        }

        // POST: /Producto/Crear
        [HttpPost]
        public IActionResult Crear(Producto producto)
        {
            if (ModelState.IsValid)
            {
                using (var conexion = _conexionBD.ObtenerConexion())
                {
                    string query = "INSERT INTO productos (nombre, id_categoria, stock, precio) VALUES (@nombre, @id_categoria, @stock, @precio)";
                    using (var cmd = new MySqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
                        cmd.Parameters.AddWithValue("@id_categoria", producto.IdCategoria);
                        cmd.Parameters.AddWithValue("@stock", producto.Stock);
                        cmd.Parameters.AddWithValue("@precio", producto.Precio);
                        cmd.ExecuteNonQuery();
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categorias = ObtenerCategorias();
            return View(producto);
        }

        // GET: /Producto/Editar/5
        public IActionResult Editar(int id)
        {
            Producto? producto = null;
            using (var conexion = _conexionBD.ObtenerConexion())
            {
                string query = "SELECT id, nombre, id_categoria, stock, precio FROM productos WHERE id = @id";
                using (var cmd = new MySqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            producto = new Producto
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Nombre = reader["nombre"].ToString() ?? "",
                                IdCategoria = Convert.ToInt32(reader["id_categoria"]),
                                Stock = Convert.ToInt32(reader["stock"]),
                                Precio = Convert.ToDecimal(reader["precio"])
                            };
                        }
                    }
                }
            }

            if (producto == null) return NotFound();

            ViewBag.Categorias = ObtenerCategorias();
            return View(producto);
        }

        // POST: /Producto/Editar
        [HttpPost]
        public IActionResult Editar(Producto producto)
        {
            if (ModelState.IsValid)
            {
                using (var conexion = _conexionBD.ObtenerConexion())
                {
                    string query = "UPDATE productos SET nombre = @nombre, id_categoria = @id_categoria, stock = @stock, precio = @precio WHERE id = @id";
                    using (var cmd = new MySqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@id", producto.Id);
                        cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
                        cmd.Parameters.AddWithValue("@id_categoria", producto.IdCategoria);
                        cmd.Parameters.AddWithValue("@stock", producto.Stock);
                        cmd.Parameters.AddWithValue("@precio", producto.Precio);
                        cmd.ExecuteNonQuery();
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categorias = ObtenerCategorias();
            return View(producto);
        }

        // POST: /Producto/Eliminar/5
        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            using (var conexion = _conexionBD.ObtenerConexion())
            {
                string query = "DELETE FROM productos WHERE id = @id";
                using (var cmd = new MySqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // Método auxiliar para cargar las categorías en las listas desplegables (Select)
        private List<Categoria> ObtenerCategorias()
        {
            List<Categoria> categorias = new List<Categoria>();
            using (var conexion = _conexionBD.ObtenerConexion())
            {
                string query = "SELECT id, nombre FROM categorias";
                using (var cmd = new MySqlCommand(query, conexion))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categorias.Add(new Categoria
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Nombre = reader["nombre"].ToString() ?? ""
                            });
                        }
                    }
                }
            }
            return categorias;
        }
    }
}