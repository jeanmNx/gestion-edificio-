using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using EdificioC2.Models;

namespace EdificioC2.Controllers
{
    public class HorarioController : Controller
    {
        // ========================
        // Helpers de conexión/SQL
        // ========================
        private readonly string _cn = ConfigurationManager.ConnectionStrings["MiConexion"].ConnectionString;

        // ========================
        // ACCIÓN: LISTADO (GET)
        // /Horarios o /Horarios/Index
        // ========================
        [HttpGet]
        public ActionResult Index()
        {
            var lista = new List<Horario>();
            const string query = @"
                SELECT HorarioId, DocentesId, MateriaId, CarreraId, IdAula, IdOficina,
                       Fecha, DiaSemana, HoraInicio, HoraFin, TipoEvento, Seccion, Observaciones
                FROM dbo.Horario
                ORDER BY Fecha, HoraInicio;";

            try
            {
                using (var conn = new SqlConnection(_cn))
                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            lista.Add(MapHorario(rd));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al leer datos: " + ex.Message;
            }

            return View(lista);
        }

        // ========================
        // ACCIÓN: CREAR (GET)
        // /Horarios/Crear
        // ========================
        [HttpGet]
        public ActionResult Crear()
        {
            CargarListas();
            return View();
        }

        // ========================
        // ACCIÓN: CREAR (POST)
        // /Horarios/Crear
        // ========================
        [HttpPost]
        public ActionResult Crear(Horario nuevo)
        {
            // Validaciones de dominio mínimas (puedes quitarlas si prefieres)
            if (nuevo.HoraFin <= nuevo.HoraInicio)
                ModelState.AddModelError("", "Hora fin debe ser mayor que hora inicio.");

            bool recursoOk = (nuevo.IdAula.HasValue ^ nuevo.IdOficina.HasValue); // XOR: exactamente uno
            if (!recursoOk)
                ModelState.AddModelError("", "Debes seleccionar AULA u OFICINA (exactamente uno).");

            if (!ModelState.IsValid)
            {
                CargarListas();
                return View(nuevo);
            }

            const string query = @"
                INSERT INTO dbo.Horario
                (DocentesId, MateriaId, CarreraId, IdAula, IdOficina,
                 Fecha, DiaSemana, HoraInicio, HoraFin, TipoEvento, Seccion, Observaciones)
                VALUES
                (@DocentesId, @MateriaId, @CarreraId, @IdAula, @IdOficina,
                 @Fecha, @DiaSemana, @HoraInicio, @HoraFin, @TipoEvento, @Seccion, @Observaciones);";

            try
            {
                using (var conn = new SqlConnection(_cn))
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@DocentesId", SqlDbType.Int).Value = (object)nuevo.DocentesId ?? DBNull.Value;
                    cmd.Parameters.Add("@MateriaId", SqlDbType.Int).Value = (object)nuevo.MateriaId ?? DBNull.Value;
                    cmd.Parameters.Add("@CarreraId", SqlDbType.Int).Value = (object)nuevo.CarreraId ?? DBNull.Value;
                    cmd.Parameters.Add("@IdAula", SqlDbType.Int).Value = (object)nuevo.IdAula ?? DBNull.Value;
                    cmd.Parameters.Add("@IdOficina", SqlDbType.Int).Value = (object)nuevo.IdOficina ?? DBNull.Value;

                    cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = nuevo.Fecha.Date;
                    cmd.Parameters.Add("@DiaSemana", SqlDbType.TinyInt).Value = nuevo.DiaSemana;
                    cmd.Parameters.Add("@HoraInicio", SqlDbType.Time).Value = nuevo.HoraInicio;
                    cmd.Parameters.Add("@HoraFin", SqlDbType.Time).Value = nuevo.HoraFin;
                    cmd.Parameters.Add("@TipoEvento", SqlDbType.TinyInt).Value = nuevo.TipoEvento;
                    cmd.Parameters.Add("@Seccion", SqlDbType.NVarChar, 20).Value = (object)nuevo.Seccion ?? DBNull.Value;
                    cmd.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 200).Value = (object)nuevo.Observaciones ?? DBNull.Value;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                ViewBag.MensajeExito = "¡Horario guardado correctamente!";
                CargarListas();
                return View(); // puedes redirigir a Index si prefieres
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                CargarListas();
                return View(nuevo);
            }
        }

        // ========================
        // ACCIÓN: EDITAR (GET)
        // /Horarios/Editar/5
        // ========================
        [HttpGet]
        public ActionResult Editar(int id)
        {
            Horario horario = null;
            const string query = @"
                SELECT HorarioId, DocentesId, MateriaId, CarreraId, IdAula, IdOficina,
                       Fecha, DiaSemana, HoraInicio, HoraFin, TipoEvento, Seccion, Observaciones
                FROM dbo.Horario
                WHERE HorarioId = @Id;";

            try
            {
                using (var conn = new SqlConnection(_cn))
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    conn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                            horario = MapHorario(rd);
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al obtener el horario: " + ex.Message;
            }

            if (horario == null) return HttpNotFound();

            CargarListas();
            return View(horario);
        }

        // GET: Horario/Analisis
        public ActionResult Analisis()
        {
            var resumen = new List<AnalisisTurno>();

            string query = @"
        SELECT 
            CASE 
                WHEN DATEPART(HOUR, HoraInicio) BETWEEN 6 AND 11 THEN 'Matutino'
                WHEN DATEPART(HOUR, HoraInicio) BETWEEN 12 AND 17 THEN 'Vespertino'
                WHEN DATEPART(HOUR, HoraInicio) BETWEEN 18 AND 22 THEN 'Nocturno'
                ELSE 'Otro'
            END AS Turno,
            COUNT(*) AS Total
        FROM Horario
        GROUP BY 
            CASE 
                WHEN DATEPART(HOUR, HoraInicio) BETWEEN 6 AND 11 THEN 'Matutino'
                WHEN DATEPART(HOUR, HoraInicio) BETWEEN 12 AND 17 THEN 'Vespertino'
                WHEN DATEPART(HOUR, HoraInicio) BETWEEN 18 AND 22 THEN 'Nocturno'
                ELSE 'Otro'
            END";

            using (var conn = new SqlConnection(_cn))
            using (var cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    resumen.Add(new AnalisisTurno
                    {
                        Turno = reader["Turno"].ToString(),
                        Total = Convert.ToInt32(reader["Total"])
                    });
                }
            }

            return View(resumen);
        }










        // ========================
        // ACCIÓN: EDITAR (POST)
        // /Horarios/Editar
        // ========================
        [HttpPost]
        public ActionResult Editar(Horario editado)
        {
            if (editado.HoraFin <= editado.HoraInicio)
                ModelState.AddModelError("", "Hora fin debe ser mayor que hora inicio.");

            bool recursoOk = (editado.IdAula.HasValue ^ editado.IdOficina.HasValue);
            if (!recursoOk)
                ModelState.AddModelError("", "Debes seleccionar AULA u OFICINA (exactamente uno).");

            if (!ModelState.IsValid)
            {
                CargarListas();
                return View(editado);
            }

            const string query = @"
                UPDATE dbo.Horario SET
                    DocentesId = @DocentesId,
                    MateriaId  = @MateriaId,
                    CarreraId  = @CarreraId,
                    IdAula     = @IdAula,
                    IdOficina  = @IdOficina,
                    Fecha      = @Fecha,
                    DiaSemana  = @DiaSemana,
                    HoraInicio = @HoraInicio,
                    HoraFin    = @HoraFin,
                    TipoEvento = @TipoEvento,
                    Seccion    = @Seccion,
                    Observaciones = @Observaciones
                WHERE HorarioId = @HorarioId;";

            try
            {
                using (var conn = new SqlConnection(_cn))
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@DocentesId", SqlDbType.Int).Value = (object)editado.DocentesId ?? DBNull.Value;
                    cmd.Parameters.Add("@MateriaId", SqlDbType.Int).Value = (object)editado.MateriaId ?? DBNull.Value;
                    cmd.Parameters.Add("@CarreraId", SqlDbType.Int).Value = (object)editado.CarreraId ?? DBNull.Value;
                    cmd.Parameters.Add("@IdAula", SqlDbType.Int).Value = (object)editado.IdAula ?? DBNull.Value;
                    cmd.Parameters.Add("@IdOficina", SqlDbType.Int).Value = (object)editado.IdOficina ?? DBNull.Value;

                    cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = editado.Fecha.Date;
                    cmd.Parameters.Add("@DiaSemana", SqlDbType.TinyInt).Value = editado.DiaSemana;
                    cmd.Parameters.Add("@HoraInicio", SqlDbType.Time).Value = editado.HoraInicio;
                    cmd.Parameters.Add("@HoraFin", SqlDbType.Time).Value = editado.HoraFin;
                    cmd.Parameters.Add("@TipoEvento", SqlDbType.TinyInt).Value = editado.TipoEvento;
                    cmd.Parameters.Add("@Seccion", SqlDbType.NVarChar, 20).Value = (object)editado.Seccion ?? DBNull.Value;
                    cmd.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 200).Value = (object)editado.Observaciones ?? DBNull.Value;

                    cmd.Parameters.Add("@HorarioId", SqlDbType.Int).Value = editado.HorarioId;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                CargarListas();
                return View(editado);
            }
        }

        // ========================
        // ACCIÓN: ELIMINAR (GET)
        // /Horarios/Eliminar/5
        // ========================
        [HttpGet]
        public ActionResult Eliminar(int id)
        {
            Horario horario = null;
            const string query = @"
                SELECT HorarioId, DocentesId, MateriaId, CarreraId, IdAula, IdOficina,
                       Fecha, DiaSemana, HoraInicio, HoraFin, TipoEvento, Seccion, Observaciones
                FROM dbo.Horario
                WHERE HorarioId = @Id;";

            try
            {
                using (var conn = new SqlConnection(_cn))
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    conn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                            horario = MapHorario(rd);
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "No se pudieron obtener los datos: " + ex.Message;
                return View(new Horario());
            }

            if (horario == null) return HttpNotFound();
            return View(horario);
        }

        // ========================
        // ACCIÓN: ELIMINAR (POST)
        // /Horarios/Eliminar
        // ========================
        [HttpPost, ActionName("Eliminar")]
        public ActionResult EliminarConfirmado(int id)
        {
            const string query = "DELETE FROM dbo.Horario WHERE HorarioId = @Id;";

            try
            {
                using (var conn = new SqlConnection(_cn))
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al eliminar: " + ex.Message;
                return RedirectToAction("Eliminar", new { id });
            }
        }

        // ========================
        // Helpers de mapeo y dropdowns
        // ========================
        private static Horario MapHorario(SqlDataReader rd)
        {
            return new Horario
            {
                HorarioId = Convert.ToInt32(rd["HorarioId"]),
                DocentesId = rd["DocentesId"] == DBNull.Value ? (int?)null : Convert.ToInt32(rd["DocentesId"]),
                MateriaId = rd["MateriaId"] == DBNull.Value ? (int?)null : Convert.ToInt32(rd["MateriaId"]),
                CarreraId = rd["CarreraId"] == DBNull.Value ? (int?)null : Convert.ToInt32(rd["CarreraId"]),
                IdAula = rd["IdAula"] == DBNull.Value ? (int?)null : Convert.ToInt32(rd["IdAula"]),
                IdOficina = rd["IdOficina"] == DBNull.Value ? (int?)null : Convert.ToInt32(rd["IdOficina"]),
                Fecha = Convert.ToDateTime(rd["Fecha"]),
                DiaSemana = Convert.ToByte(rd["DiaSemana"]),
                HoraInicio = (TimeSpan)rd["HoraInicio"],
                HoraFin = (TimeSpan)rd["HoraFin"],
                TipoEvento = Convert.ToByte(rd["TipoEvento"]),
                Seccion = rd["Seccion"] == DBNull.Value ? null : rd["Seccion"].ToString(),
                Observaciones = rd["Observaciones"] == DBNull.Value ? null : rd["Observaciones"].ToString()
            };
        }

        // Carga listas para dropdowns usando pares Id/Texto
        private void CargarListas()
        {
            ViewBag.DocentesId = ObtenerSelectList("SELECT DocentesId AS Id, Nombre AS Texto FROM dbo.Docentes ORDER BY Nombre;");
            ViewBag.MateriaId = ObtenerSelectList("SELECT MateriaId  AS Id, Nombre AS Texto FROM dbo.Materia  ORDER BY Nombre;");
            ViewBag.CarreraId = ObtenerSelectList("SELECT CarreraId  AS Id, Nombre AS Texto FROM dbo.Carrera  ORDER BY Nombre;");
            ViewBag.IdAula = ObtenerSelectList("SELECT IdAula     AS Id, CodigoAula    AS Texto FROM dbo.Aula    ORDER BY CodigoAula;");
            ViewBag.IdOficina = ObtenerSelectList("SELECT IdOficina  AS Id, CodigoOficina AS Texto FROM dbo.Oficina ORDER BY CodigoOficina;");
        }

        private List<SelectListItem> ObtenerSelectList(string query)
        {
            var items = new List<SelectListItem>();
            try
            {
                using (var conn = new SqlConnection(_cn))
                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            items.Add(new SelectListItem
                            {
                                Value = rd["Id"].ToString(),
                                Text = rd["Texto"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // En caso de error, devolvemos lista vacía y marcamos mensaje en ViewBag
                ViewBag.ErrorDropdowns = "Error cargando listas: " + ex.Message;
            }
            return items;
        }
    }
}