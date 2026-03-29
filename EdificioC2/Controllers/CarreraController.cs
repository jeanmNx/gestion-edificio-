using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EdificioC2.Models;

namespace EdificioC2.Controllers
{
    public class CarreraController : Controller
    {
        // --- ACCIONES CRUD ---

        // GET: Carrera (Index - Leer)
        public ActionResult Index()
        {
            var listaCarreras = new List<Carrera>();
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;

            // ----- MUY IMPORTANTE -----
            // Verifica que los nombres de tabla y columnas coincidan EXACTAMENTE con tu BD.
            string query = @"SELECT CarreraId, Nombre, Descripcion
                             FROM Carrera
                             ORDER BY Nombre;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        listaCarreras.Add(new Carrera
                        {
                            CarreraId = Convert.ToInt32(reader["CarreraId"]),
                            Nombre = reader["Nombre"].ToString(),
                            Descripcion = reader["Descripcion"] == DBNull.Value ? null : reader["Descripcion"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "ERROR EN LA BASE DE DATOS: " + ex.Message;
            }

            return View(listaCarreras);
        }

        // GET: Carrera/Crear
        public ActionResult Crear()
        {
            return View();
        }

        // POST: Carrera/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(Carrera nuevaCarrera)
        {
            if (ModelState.IsValid)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
                string query = @"INSERT INTO Carrera (Nombre, Descripcion)
                                 VALUES (@Nombre, @Descripcion);";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nombre", nuevaCarrera.Nombre);
                    cmd.Parameters.AddWithValue("@Descripcion", (object)nuevaCarrera.Descripcion ?? DBNull.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return RedirectToAction("Index");
                }
            }

            // Si el modelo no es válido, devolvemos el formulario con errores
            return View(nuevaCarrera);
        }

        // GET: Carrera/Editar/5
        public ActionResult Editar(int id)
        {
            Carrera carrera = null;
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = @"SELECT CarreraId, Nombre, Descripcion
                             FROM Carrera
                             WHERE CarreraId = @CarreraId;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CarreraId", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    carrera = new Carrera
                    {
                        CarreraId = Convert.ToInt32(reader["CarreraId"]),
                        Nombre = reader["Nombre"].ToString(),
                        Descripcion = reader["Descripcion"] == DBNull.Value ? null : reader["Descripcion"].ToString()
                    };
                }
            }

            if (carrera == null) return HttpNotFound();

            return View(carrera);
        }

        // POST: Carrera/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(Carrera carreraEditada)
        {
            if (ModelState.IsValid)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
                string query = @"UPDATE Carrera
                                 SET Nombre = @Nombre,
                                     Descripcion = @Descripcion
                                 WHERE CarreraId = @CarreraId;";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nombre", carreraEditada.Nombre);
                    cmd.Parameters.AddWithValue("@Descripcion", (object)carreraEditada.Descripcion ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CarreraId", carreraEditada.CarreraId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return RedirectToAction("Index");
                }
            }

            return View(carreraEditada);
        }

        // GET: Carrera/Eliminar/5
        public ActionResult Eliminar(int id)
        {
            Carrera carrera = null;
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = @"SELECT CarreraId, Nombre, Descripcion
                             FROM Carrera
                             WHERE CarreraId = @CarreraId;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CarreraId", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    carrera = new Carrera
                    {
                        CarreraId = Convert.ToInt32(reader["CarreraId"]),
                        Nombre = reader["Nombre"].ToString(),
                        Descripcion = reader["Descripcion"] == DBNull.Value ? null : reader["Descripcion"].ToString()
                    };
                }
            }

            if (carrera == null) return HttpNotFound();

            return View(carrera);
        }

        // POST: Carrera/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarConfirmado(int id)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = @"DELETE FROM Carrera WHERE CarreraId = @CarreraId;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CarreraId", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}