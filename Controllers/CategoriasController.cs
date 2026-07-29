using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using ComercializadoraAricaApp.Models;

namespace ComercializadoraAricaApp.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly ConexionBD _conexionBD;

        public CategoriasController(IConfiguration configuration)
        {
            _conexionBD = new ConexionBD(configuration);
        }

        // GET: /Categorias/Index
        public IActionResult Index()
        {
            List<Categoria> lista = new List<Categoria>();

            using (var conexion = _conexionBD.ObtenerConexion())
            {
                string query = "SELECT id, nombre, descripcion FROM categorias ORDER BY id DESC";
                using (var cmd = new MySqlCommand(query, conexion))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Categoria
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Nombre = reader["nombre"].ToString() ?? "",
                                Descripcion = reader["descripcion"] != DBNull.Value ? reader["descripcion"].ToString()! : "-"
                            });
                        }
                    }
                }
            }
            return View(lista);
        }

        // GET: /Categorias/Crear
        public IActionResult Crear()
        {
            return View();
        }

        // POST: /Categorias/Crear
        [HttpPost]
        public IActionResult Crear(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                ModelState.AddModelError("", "El nombre de la categoría es obligatorio.");
                return View(categoria);
            }

            using (var conexion = _conexionBD.ObtenerConexion())
            {
                string query = "INSERT INTO categorias (nombre, descripcion) VALUES (@nombre, @descripcion)";
                using (var cmd = new MySqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@nombre", categoria.Nombre);
                    cmd.Parameters.AddWithValue("@descripcion", (object?)categoria.Descripcion ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: /Categorias/Editar/5
        public IActionResult Editar(int id)
        {
            Categoria? categoria = null;

            using (var conexion = _conexionBD.ObtenerConexion())
            {
                string query = "SELECT id, nombre, descripcion FROM categorias WHERE id = @id";
                using (var cmd = new MySqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            categoria = new Categoria
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Nombre = reader["nombre"].ToString() ?? "",
                                Descripcion = reader["descripcion"] != DBNull.Value ? reader["descripcion"].ToString()! : ""
                            };
                        }
                    }
                }
            }

            if (categoria == null) return NotFound();
            return View(categoria);
        }

        // POST: /Categorias/Editar/5
        [HttpPost]
        public IActionResult Editar(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                ModelState.AddModelError("", "El nombre de la categoría es obligatorio.");
                return View(categoria);
            }

            using (var conexion = _conexionBD.ObtenerConexion())
            {
                string query = "UPDATE categorias SET nombre = @nombre, descripcion = @descripcion WHERE id = @id";
                using (var cmd = new MySqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", categoria.Id);
                    cmd.Parameters.AddWithValue("@nombre", categoria.Nombre);
                    cmd.Parameters.AddWithValue("@descripcion", (object?)categoria.Descripcion ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: /Categorias/Eliminar/5
        public IActionResult Eliminar(int id)
        {
            Categoria? categoria = null;

            using (var conexion = _conexionBD.ObtenerConexion())
            {
                string query = "SELECT id, nombre, descripcion FROM categorias WHERE id = @id";
                using (var cmd = new MySqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            categoria = new Categoria
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Nombre = reader["nombre"].ToString() ?? "",
                                Descripcion = reader["descripcion"] != DBNull.Value ? reader["descripcion"].ToString()! : ""
                            };
                        }
                    }
                }
            }

            if (categoria == null) return NotFound();
            return View(categoria);
        }

        // POST: /Categorias/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        public IActionResult ConfirmarEliminar(int id)
        {
            try
            {
                using (var conexion = _conexionBD.ObtenerConexion())
                {
                    string query = "DELETE FROM categorias WHERE id = @id";
                    using (var cmd = new MySqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "No se puede eliminar la categoría porque tiene productos asociados. Error: " + ex.Message);
                return View();
            }
        }
    }
}