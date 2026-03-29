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
    public class OficinaController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            var listaOficinas = new List<Oficina>();
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = "SELECT IdOficina, CodigoOficina, Nombre, Piso FROM Oficina";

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
                            var oficina = new Oficina
                            {
                                IdOficina = Convert.ToInt32(reader["IdOficina"]),
                                CodigoOficina = reader["CodigoOficina"].ToString(),
                                Nombre = reader["Nombre"].ToString(),
                                Piso = Convert.ToInt32(reader["Piso"])
                            };

                            listaOficinas.Add(oficina);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al obtener las oficinas: " + ex.Message;
            }

            return View(listaOficinas);
        }

      

        // CREAR (GET)
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        // CREAR (POST)
        [HttpPost]
        public ActionResult Create(Oficina nuevaOficina)
        {
            if (ModelState.IsValid)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
                string query = "INSERT INTO Oficina (CodigoOficina, Nombre, Piso) VALUES (@CodigoOficina, @Nombre, @Piso)";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@CodigoOficina", nuevaOficina.CodigoOficina);
                            cmd.Parameters.AddWithValue("@Nombre", nuevaOficina.Nombre);
                            cmd.Parameters.AddWithValue("@Piso", nuevaOficina.Piso);

                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    TempData["MensajeExito"] = "¡Oficina creada correctamente!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar la oficina: " + ex.Message);
                }
            }

            return View(nuevaOficina);
        }

        // EDITAR (GET)
        [HttpGet]
        public ActionResult Edit(int id)
        {
            Oficina oficina = new Oficina();
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = "SELECT IdOficina, CodigoOficina, Nombre, Piso FROM Oficina WHERE IdOficina = @IdOficina";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdOficina", id);
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            oficina.IdOficina = Convert.ToInt32(reader["IdOficina"]);
                            oficina.CodigoOficina = reader["CodigoOficina"].ToString();
                            oficina.Nombre = reader["Nombre"].ToString();
                            oficina.Piso = Convert.ToInt32(reader["Piso"]);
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
                ViewBag.Error = "Error al obtener la oficina: " + ex.Message;
            }

            return View(oficina);
        }

        // DETALLES (GET)
        [HttpGet]
        public ActionResult Details(int id)
        {
            Oficina oficina = new Oficina();
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = "SELECT IdOficina, CodigoOficina, Nombre, Piso FROM Oficina WHERE IdOficina = @IdOficina";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdOficina", id);
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            oficina.IdOficina = Convert.ToInt32(reader["IdOficina"]);
                            oficina.CodigoOficina = reader["CodigoOficina"].ToString();
                            oficina.Nombre = reader["Nombre"].ToString();
                            oficina.Piso = Convert.ToInt32(reader["Piso"]);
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
                ViewBag.Error = "Error al obtener detalles de la oficina: " + ex.Message;
            }

            return View(oficina);
        }



        // EDITAR (POST)
        [HttpPost]
        public ActionResult Edit(Oficina oficinaEditada)
        {
            if (ModelState.IsValid)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
                string query = "UPDATE Oficina SET CodigoOficina = @CodigoOficina, Nombre = @Nombre, Piso = @Piso WHERE IdOficina = @IdOficina";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@CodigoOficina", oficinaEditada.CodigoOficina);
                            cmd.Parameters.AddWithValue("@Nombre", oficinaEditada.Nombre);
                            cmd.Parameters.AddWithValue("@Piso", oficinaEditada.Piso);
                            cmd.Parameters.AddWithValue("@IdOficina", oficinaEditada.IdOficina);

                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al actualizar la oficina: " + ex.Message);
                }
            }

            return View(oficinaEditada);
        }

        // ELIMINAR (GET)
        [HttpGet]
        public ActionResult Delete(int id)
        {
            Oficina oficina = new Oficina();
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = "SELECT IdOficina, CodigoOficina, Nombre, Piso FROM Oficina WHERE IdOficina = @IdOficina";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdOficina", id);
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            oficina.IdOficina = Convert.ToInt32(reader["IdOficina"]);
                            oficina.CodigoOficina = reader["CodigoOficina"].ToString();
                            oficina.Nombre = reader["Nombre"].ToString();
                            oficina.Piso = Convert.ToInt32(reader["Piso"]);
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
                ViewBag.Error = "Error al obtener la oficina: " + ex.Message;
                return View(new Oficina());
            }

            return View(oficina);
        }

        // ELIMINAR (POST)
        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = "DELETE FROM Oficina WHERE IdOficina = @IdOficina";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdOficina", id);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al eliminar la oficina: " + ex.Message;
                return RedirectToAction("Delete", new { id = id });
            }
        }



    }
}