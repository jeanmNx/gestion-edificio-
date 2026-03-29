using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Web.Mvc;
using proyectoAulas.Models;

namespace proyectoAulas.Controllers
{
    public class AulaController : Controller
    {
        // ACCIÓN 1: Muestra el formulario vacío.
        // Se ejecuta cuando alguien visita la URL /Aula/Crear (GET)
        [HttpGet]
        public ActionResult Crear()
        {
            return View();
        }

        // ACCIÓN 2: Procesa los datos del formulario que se envió.
        // Se ejecuta cuando se hace clic en el botón "Guardar" del formulario (POST)
        [HttpPost]
        public ActionResult Crear(Aula nuevaAula)
        {
            // ModelState.IsValid verifica si los datos recibidos cumplen
            // con las reglas que pusimos en el Modelo (Required, Range, etc.)
            if (ModelState.IsValid)
            {
                // La lógica para guardar en la base de datos es muy similar a la anterior
                string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
                string query = "INSERT INTO Aula (CodigoAula, Piso, Capacidad) VALUES (@CodigoAula, @Piso, @Capacidad)";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@CodigoAula", nuevaAula.CodigoAula);
                            cmd.Parameters.AddWithValue("@Piso", nuevaAula.Piso);
                            cmd.Parameters.AddWithValue("@Capacidad", nuevaAula.Capacidad);

                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }
                    // Si todo sale bien, podemos redirigir a otra página o mostrar un mensaje.
                    // Por ahora, agregamos un mensaje de éxito.
                    ViewBag.MensajeExito = "¡Aula guardada correctamente!";
                    return View();
                }
                catch (Exception ex)
                {
                    // Si hay un error, lo agregamos al ModelState para mostrarlo en la vista
                    ModelState.AddModelError("", "Error al guardar en la base de datos: " + ex.Message);
                }
            }

            // Si el modelo no es válido (o si hubo un error), volvemos a mostrar el formulario
            // con los datos que el usuario ya había ingresado y los mensajes de error.
            return View(nuevaAula);
        }
        // TAREA C: Se ejecuta cuando el usuario visita /Aula/Index o /Aula.
                               // Su trabajo es buscar todas las aulas en la BD y pasarlas a la vista.
        [HttpGet]
        public ActionResult Index()
        {
            // 1. Crear una lista vacía donde guardaremos las aulas.
            var listaAulas = new List<Aula>();

            // 2. Obtener la cadena de conexión desde Web.config.
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;

            // 3. Definir la consulta SQL para seleccionar todos los registros.
            string query = "SELECT IdAula, CodigoAula, Piso, Capacidad FROM Aula";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();

                        // 4. Usar un SqlDataReader para leer los resultados de la consulta, fila por fila.
                        SqlDataReader reader = cmd.ExecuteReader();

                        // 5. Mientras haya filas para leer, seguir en el bucle.
                        while (reader.Read())
                        {
                            // 6. Por cada fila, crear un nuevo objeto Aula.
                            var aula = new Aula
                            {
                                // 7. Llenar sus propiedades con los datos de la fila actual.
                                IdAula = Convert.ToInt32(reader["IdAula"]),
                                CodigoAula = reader["CodigoAula"].ToString(),
                                Piso = Convert.ToInt32(reader["Piso"]),
                                Capacidad = Convert.ToInt32(reader["Capacidad"])
                            };

                            // 8. Añadir el objeto aula a nuestra lista.
                            listaAulas.Add(aula);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // En un proyecto real, aquí manejaríamos el error de forma más elegante.
                // Por ahora, si falla, pasaremos una lista vacía a la vista.
                // Puedes añadir un mensaje de error en el ViewBag si quieres.
                ViewBag.Error = "Error al leer los datos de la base de datos: " + ex.Message;
            }

            // 9. Enviar la lista completa de aulas a la Vista para que la muestre.
            return View(listaAulas);
        }


        // TAREA D (Parte 1): Muestra el formulario con los datos del aula a editar.
        // Se activa cuando el usuario visita /Aula/Editar/5
        [HttpGet]
        public ActionResult Editar(int id)
        {
            Aula aula = new Aula();
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            // Usamos una consulta con WHERE para obtener solo el aula con el ID específico.
            string query = "SELECT IdAula, CodigoAula, Piso, Capacidad FROM Aula WHERE IdAula = @IdAula";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdAula", id);
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            aula.IdAula = Convert.ToInt32(reader["IdAula"]);
                            aula.CodigoAula = reader["CodigoAula"].ToString();
                            aula.Piso = Convert.ToInt32(reader["Piso"]);
                            aula.Capacidad = Convert.ToInt32(reader["Capacidad"]);
                        }
                        else
                        {
                            // Si no se encuentra un aula con ese ID, podemos mostrar un error.
                            return HttpNotFound();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al obtener los datos del aula: " + ex.Message;
            }

            // Enviamos el objeto 'aula' (con los datos ya cargados) a la vista de edición.
            return View(aula);
        }


        // TAREA D (Parte 2): Procesa los datos modificados y los guarda en la BD.
        // Se activa cuando el usuario presiona "Guardar" en el formulario de edición.
        [HttpPost]
        public ActionResult Editar(Aula aulaEditada)
        {
            if (ModelState.IsValid)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
                // La consulta ahora es un UPDATE para actualizar el registro existente.
                string query = "UPDATE Aula SET CodigoAula = @CodigoAula, Piso = @Piso, Capacidad = @Capacidad WHERE IdAula = @IdAula";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            // Pasamos todos los parámetros, incluyendo el IdAula para el WHERE.
                            cmd.Parameters.AddWithValue("@CodigoAula", aulaEditada.CodigoAula);
                            cmd.Parameters.AddWithValue("@Piso", aulaEditada.Piso);
                            cmd.Parameters.AddWithValue("@Capacidad", aulaEditada.Capacidad);
                            cmd.Parameters.AddWithValue("@IdAula", aulaEditada.IdAula);

                            conn.Open();
                            cmd.ExecuteNonQuery();

                            // Si el guardado es exitoso, redirigimos al usuario a la lista principal.
                            return RedirectToAction("Index");
                        }
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar los cambios: " + ex.Message);
                }
            }
            // Si el modelo no es válido o hay un error, volvemos a mostrar el formulario de edición.
            return View(aulaEditada);
        }

        // TAREA E (Parte 1): Muestra la página de confirmación de borrado.
                               // Se activa cuando el usuario visita /Aula/Eliminar/5.
                               // La lógica es casi idéntica a la parte GET de Editar.
        [HttpGet]
        public ActionResult Eliminar(int id)
        {
            Aula aula = new Aula();
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            string query = "SELECT IdAula, CodigoAula, Piso, Capacidad FROM Aula WHERE IdAula = @IdAula";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdAula", id);
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            aula.IdAula = Convert.ToInt32(reader["IdAula"]);
                            aula.CodigoAula = reader["CodigoAula"].ToString();
                            aula.Piso = Convert.ToInt32(reader["Piso"]);
                            aula.Capacidad = Convert.ToInt32(reader["Capacidad"]);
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
                // Si hay un error, lo pasamos a la vista para mostrarlo.
                ViewBag.Error = "No se pudieron obtener los datos del aula a eliminar: " + ex.Message;
                // Creamos un objeto vacío para evitar un error en la vista.
                return View(new Aula());
            }

            return View(aula);
        }

        // TAREA E (Parte 2): Ejecuta el borrado después de la confirmación.
        // Se activa cuando el usuario presiona el botón "Eliminar" en la página de confirmación.
        [HttpPost, ActionName("Eliminar")]
        public ActionResult EliminarConfirmado(int id)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;
            // La consulta ahora es un DELETE para borrar el registro.
            string query = "DELETE FROM Aula WHERE IdAula = @IdAula";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdAula", id);
                        conn.Open();
                        cmd.ExecuteNonQuery();

                        // Si el borrado es exitoso, redirigimos al usuario a la lista principal.
                        return RedirectToAction("Index");
                    }
                }
            }
            catch (Exception ex)
            {
                // Si hay un error, lo ideal sería volver a la página de confirmación con un mensaje.
                // Redirigir a la vista de confirmación con el error.
                TempData["Error"] = "Error al eliminar el aula: " + ex.Message;
                return RedirectToAction("Eliminar", new { id = id });
            }
        }

    }
}