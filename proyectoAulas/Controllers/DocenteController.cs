using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using proyectoAulas.Models;

namespace proyectoAulas.Controllers
{

    public class DocenteController : Controller
    {
        // ACCIÓN 1: Mostrar formulario vacío (GET)
        [HttpGet]
        public ActionResult Crear()
        {
            return View();
        }

        // ACCIÓN 2: Procesar datos del formulario (POST)
        [HttpPost]
        public ActionResult Crear(Docente nuevoDocente)
        {
            if (ModelState.IsValid)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
                string query = "INSERT INTO Docentes (Nombre, Correo, Facultad, CodigoAula) VALUES (@Nombre, @Correo, @Facultad, @CodigoAula)";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Nombre", nuevoDocente.Nombre);
                            cmd.Parameters.AddWithValue("@Correo", nuevoDocente.Correo);
                            cmd.Parameters.AddWithValue("@Facultad", nuevoDocente.Facultad);
                            cmd.Parameters.AddWithValue("@CodigoAula", nuevoDocente.CodigoAula);

                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }
                    ViewBag.MensajeExito = "¡Docente guardado correctamente!";
                    return View();
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar en la base de datos: " + ex.Message);
                }
            }
            return View(nuevoDocente);
        }

        // LISTAR TODOS LOS DOCENTES
        [HttpGet]
        public ActionResult Index()
        {
            var listaDocentes = new List<Docente>();
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = "SELECT DocentesId, Nombre, Correo, Facultad, CodigoAula FROM Docentes";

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
                            var docente = new Docente
                            {
                                DocentesId = Convert.ToInt32(reader["DocentesId"]),
                                Nombre = reader["Nombre"].ToString(),
                                Correo = reader["Correo"].ToString(),
                                Facultad = reader["Facultad"].ToString(),
                                CodigoAula = reader["CodigoAula"].ToString()
                            };
                            listaDocentes.Add(docente);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al leer los datos: " + ex.Message;
            }
            return View(listaDocentes);
        }

        // EDITAR (GET)
        [HttpGet]
        public ActionResult Editar(int id)
        {
            Docente docente = new Docente();
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = "SELECT DocentesId, Nombre, Correo, Facultad, CodigoAula FROM Docentes WHERE DocentesId = @DocentesId";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DocentesId", id);
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            docente.DocentesId = Convert.ToInt32(reader["DocentesId"]);
                            docente.Nombre = reader["Nombre"].ToString();
                            docente.Correo = reader["Correo"].ToString();
                            docente.Facultad = reader["Facultad"].ToString();
                            docente.CodigoAula = reader["CodigoAula"].ToString();
                        }
                        else
                        {
                            return HttpNotFound();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al obtener datos del docente: " + ex.Message;
            }
            return View(docente);
        }

        // EDITAR (POST)
        [HttpPost]
        public ActionResult Editar(Docente docenteEditado)
        {
            if (ModelState.IsValid)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
                string query = "UPDATE Docentes SET Nombre = @Nombre, Correo = @Correo, Facultad = @Facultad, CodigoAula = @CodigoAula WHERE DocentesId = @DocentesId";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Nombre", docenteEditado.Nombre);
                            cmd.Parameters.AddWithValue("@Correo", docenteEditado.Correo);
                            cmd.Parameters.AddWithValue("@Facultad", docenteEditado.Facultad);
                            cmd.Parameters.AddWithValue("@CodigoAula", docenteEditado.CodigoAula);
                            cmd.Parameters.AddWithValue("@DocentesId", docenteEditado.DocentesId);

                            conn.Open();
                            cmd.ExecuteNonQuery();
                            return RedirectToAction("Index");
                        }
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar cambios: " + ex.Message);
                }
            }
            return View(docenteEditado);
        }


        // GET: Docente/Detalles/5
        public ActionResult Details(int id)
        {
            Docente docente = new Docente();
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = "SELECT DocentesId, Nombre, Correo, Facultad, CodigoAula FROM Docentes WHERE DocentesId = @DocentesId";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DocentesId", id);
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            docente.DocentesId = Convert.ToInt32(reader["DocentesId"]);
                            docente.Nombre = reader["Nombre"].ToString();
                            docente.Correo = reader["Correo"].ToString();
                            docente.Facultad = reader["Facultad"].ToString();
                            docente.CodigoAula = reader["CodigoAula"].ToString();
                        }
                        else
                        {
                            return HttpNotFound();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al obtener detalles del docente: " + ex.Message;
            }

            return View(docente);
        }







        // ELIMINAR (GET)
        [HttpGet]
        public ActionResult Eliminar(int id)
        {
            Docente docente = new Docente();
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = "SELECT DocentesId, Nombre, Correo, Facultad, CodigoAula FROM Docentes WHERE DocentesId = @DocentesId";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DocentesId", id);
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            docente.DocentesId = Convert.ToInt32(reader["DocentesId"]);
                            docente.Nombre = reader["Nombre"].ToString();
                            docente.Correo = reader["Correo"].ToString();
                            docente.Facultad = reader["Facultad"].ToString();
                            docente.CodigoAula = reader["CodigoAula"].ToString();
                        }
                        else
                        {
                            return HttpNotFound();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al obtener datos: " + ex.Message;
                return View(new Docente());
            }

            return View(docente);
        }

        // ELIMINAR (POST)
        [HttpPost, ActionName("Eliminar")]
        public ActionResult EliminarConfirmado(int id)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = "DELETE FROM Docentes WHERE DocentesId = @DocentesId";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DocentesId", id);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        return RedirectToAction("Index");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al eliminar docente: " + ex.Message;
                return RedirectToAction("Eliminar", new { id = id });
            }
        }
    }



}