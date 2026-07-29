using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using ComercializadoraAricaApp.Models;

namespace ComercializadoraAricaApp.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly string _connectionString;

        public UsuariosController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // GET: /Usuarios/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Usuarios/Login
        [HttpPost]
        public IActionResult Login(string nombreUsuario, string clave)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT id, nombre_usuario, nombre_completo, rol FROM usuarios WHERE nombre_usuario = @user AND clave = @pass";
                
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@user", nombreUsuario);
                    cmd.Parameters.AddWithValue("@pass", clave);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            HttpContext.Session.SetString("Usuario", reader["nombre_usuario"].ToString());
                            HttpContext.Session.SetString("NombreCompleto", reader["nombre_completo"].ToString());
                            HttpContext.Session.SetString("Rol", reader["rol"].ToString());

                            return RedirectToAction("Index", "Producto");
                        }
                    }
                }
            }

            ViewBag.Error = "Usuario o clave incorrectos.";
            return View();
        }

        // GET: /Usuarios/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        // GET: /Usuarios/Crear
public IActionResult Crear()
{
    return View();
}

// POST: /Usuarios/Crear
[HttpPost]
public IActionResult Crear(Usuario usuario)
{
    if (!ModelState.IsValid)
    {
        return View(usuario);
    }

    using (MySqlConnection conn = new MySqlConnection(_connectionString))
    {
        conn.Open();
        string query = "INSERT INTO usuarios (nombre_usuario, clave, nombre_completo, rol) VALUES (@user, @pass, @nombre, @rol)";

        using (MySqlCommand cmd = new MySqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@user", usuario.NombreUsuario);
            cmd.Parameters.AddWithValue("@pass", usuario.Clave);
            cmd.Parameters.AddWithValue("@nombre", usuario.NombreCompleto);
            cmd.Parameters.AddWithValue("@rol", usuario.Rol);

            cmd.ExecuteNonQuery();
        }
    }

    return RedirectToAction("Index");
}

        // GET: /Usuarios (Listado)
        public IActionResult Index()
        {
            List<Usuario> usuarios = new List<Usuario>();

            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT id, nombre_usuario, clave, nombre_completo, rol FROM usuarios";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            usuarios.Add(new Usuario
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                NombreUsuario = reader["nombre_usuario"].ToString(),
                                Clave = reader["clave"].ToString(),
                                NombreCompleto = reader["nombre_completo"].ToString(),
                                Rol = reader["rol"].ToString()
                            });
                        }
                    }
                }
            }

            return View(usuarios);
        }
    }
}