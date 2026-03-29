using EdificioC2.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EdificioC2.Controllers
{
    public class MateriaController : Controller
    {
        // GET: Materia
        // --- MÉTODO AUXILIAR PARA CARGAR CARRERAS ---
        private void CargarCarreras()
        {
            var carreras = new List<SelectListItem>();
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = "SELECT CarreraId, Nombre FROM Carrera ORDER BY Nombre";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        carreras.Add(new SelectListItem
                        {
                            Value = reader["CarreraId"].ToString(),
                            Text = reader["Nombre"].ToString()
                        });
                    }
                }
            }
            // Guardamos la lista en el ViewBag para usarla en la vista
            ViewBag.Carreras = carreras;
        }

        // --- ACCIONES CRUD ---

        // GET: Materia (Index - Leer)

        // GET: Materia (Index - Leer)
        public ActionResult Index()
        {
            var listaMaterias = new List<Materia>();
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;

            // ----- LA PARTE MÁS IMPORTANTE Y PROPENSA A ERRORES -----
            // Revisa que cada nombre de tabla y columna aquí coincida EXACTAMENTE
            // con tu base de datos.
            string query = @"SELECT m.MateriaId, m.Nombre, m.Descripcion, m.Creditos, m.Ciclo, c.Nombre AS  NombreCarrera
                     FROM Materia m 
                     JOIN Carrera c ON m.CarreraId = c.CarreraId";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            listaMaterias.Add(new Materia
                            {
                                MateriaId = Convert.ToInt32(reader["MateriaId"]),
                                Nombre = reader["Nombre"].ToString(),
                                Descripcion = reader["Descripcion"].ToString(),
                                Creditos = Convert.ToInt32(reader["Creditos"]),
                                Ciclo = Convert.ToInt32(reader["Ciclo"]),
                                NombreCarrera = reader["NombreCarrera"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Si la consulta falla, este bloque se ejecuta.
                // Ponemos el error en el ViewBag para poder verlo en la vista.
                ViewBag.Error = "ERROR EN LA BASE DE DATOS: " + ex.Message;
            }

            return View(listaMaterias);
        }

        // GET: Materia/Crear
        public ActionResult Crear()
        {
            // Cargamos la lista de carreras para el dropdown
            CargarCarreras();
            return View();
        }

        // POST: Materia/Crear
        [HttpPost]
        public ActionResult Crear(Materia nuevaMateria)
        {
            if (ModelState.IsValid)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
                string query = "INSERT INTO Materia (Nombre, Descripcion, Creditos, Ciclo, CarreraId) VALUES (@Nombre, @Descripcion, @Creditos, @Ciclo, @CarreraId)";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", nuevaMateria.Nombre);
                        cmd.Parameters.AddWithValue("@Descripcion", (object)nuevaMateria.Descripcion ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Creditos", nuevaMateria.Creditos);
                        cmd.Parameters.AddWithValue("@Ciclo", nuevaMateria.Ciclo);
                        cmd.Parameters.AddWithValue("@CarreraId", nuevaMateria.CarreraId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        return RedirectToAction("Index");
                    }
                }
            }
            // Si el modelo no es válido, volvemos a cargar las carreras y mostramos el formulario con errores
            CargarCarreras();
            return View(nuevaMateria);
        }

        // GET: Materia/Editar/5
        public ActionResult Editar(int id)
        {
            Materia materia = null;
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = "SELECT MateriaId, Nombre, Descripcion, Creditos, Ciclo, CarreraId FROM Materia WHERE MateriaId = @MateriaId";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MateriaId", id);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        materia = new Materia
                        {
                            MateriaId = Convert.ToInt32(reader["MateriaId"]),
                            Nombre = reader["Nombre"].ToString(),
                            Descripcion = reader["Descripcion"].ToString(),
                            Creditos = Convert.ToInt32(reader["Creditos"]),
                            Ciclo = Convert.ToInt32(reader["Ciclo"]),
                            CarreraId = Convert.ToInt32(reader["CarreraId"])
                        };
                    }
                }
            }

            if (materia == null) return HttpNotFound();

            // Cargamos las carreras para el dropdown
            CargarCarreras();
            return View(materia);
        }

        // POST: Materia/Editar/5
        [HttpPost]
        public ActionResult Editar(Materia materiaEditada)
        {
            if (ModelState.IsValid)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
                string query = @"UPDATE Materia SET Nombre = @Nombre, Descripcion = @Descripcion, 
                                 Creditos = @Creditos, Ciclo = @Ciclo, CarreraId = @CarreraId 
                                 WHERE MateriaId = @MateriaId";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", materiaEditada.Nombre);
                        cmd.Parameters.AddWithValue("@Descripcion", (object)materiaEditada.Descripcion ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Creditos", materiaEditada.Creditos);
                        cmd.Parameters.AddWithValue("@Ciclo", materiaEditada.Ciclo);
                        cmd.Parameters.AddWithValue("@CarreraId", materiaEditada.CarreraId);
                        cmd.Parameters.AddWithValue("@MateriaId", materiaEditada.MateriaId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        return RedirectToAction("Index");
                    }
                }
            }
            // Si hay error, recargamos el dropdown y volvemos a la vista
            CargarCarreras();
            return View(materiaEditada);
        }

        // GET: Materia/Eliminar/5
        public ActionResult Eliminar(int id)
        {
            // La lógica para buscar la materia es similar a la de Editar (GET)
            // Se deja como ejercicio o puedes reutilizar ese código. Por simplicidad, aquí lo repetimos.
            Materia materia = null;
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = @"SELECT m.MateriaId, m.Nombre, m.Descripcion, m.Creditos, c.Nombre AS NombreCarrera
                             FROM Materia m JOIN Carrera c ON m.CarreraId = c.CarreraId 
                             WHERE MateriaId = @MateriaId";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MateriaId", id);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        materia = new Materia
                        {
                            MateriaId = Convert.ToInt32(reader["MateriaId"]),
                            Nombre = reader["Nombre"].ToString(),
                            Descripcion = reader["Descripcion"].ToString(),
                            Creditos = Convert.ToInt32(reader["Creditos"]),
                            NombreCarrera = reader["NombreCarrera"].ToString()
                        };
                    }
                }
            }
            if (materia == null) return HttpNotFound();

            return View(materia);
        }

        // POST: Materia/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        public ActionResult EliminarConfirmado(int id)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = "DELETE FROM Materia WHERE MateriaId = @MateriaId";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MateriaId", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction("Index");
        }
    }
}