using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace EdificioC2.Models
{
    [Table("Horario")]
    public class Horario : IValidatableObject
    {
        [Key]
        public int HorarioId { get; set; }

        // FK simples (opcionales)
        public int? DocentesId { get; set; }
        public int? MateriaId { get; set; }
        public int? CarreraId { get; set; }
        public int? IdAula { get; set; }
        public int? IdOficina { get; set; }

        // Datos de agenda
        [Required]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Range(1, 7, ErrorMessage = "Día de la semana debe ser 1..7 (1=Lunes ... 7=Domingo)")]
        public byte DiaSemana { get; set; }

        [Required]
        public TimeSpan HoraInicio { get; set; }

        [Required]
        public TimeSpan HoraFin { get; set; }

        // Extras
        [Range(1, 4)]
        public byte TipoEvento { get; set; } = 1; // 1=Clase, 2=Examen, 3=Reunión, 4=Mantenimiento

        [StringLength(20)]
        public string Seccion { get; set; }

        [StringLength(200)]
        public string Observaciones { get; set; }

        // Navegación (ajusta los tipos/nombres si tus entidades tienen otro nombre)
        public virtual Docente Docente { get; set; }
        public virtual Materia Materia { get; set; }
        public virtual Carrera Carrera { get; set; }
        public virtual Aula Aula { get; set; }
        public virtual Oficina Oficina { get; set; }

        // Validaciones de dominio
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (HoraFin <= HoraInicio)
                yield return new ValidationResult("Hora fin debe ser mayor que hora inicio",
                    new[] { nameof(HoraFin), nameof(HoraInicio) });

            // Exactamente un recurso
            bool tieneAula = IdAula.HasValue;
            bool tieneOficina = IdOficina.HasValue;
            if (tieneAula == tieneOficina)
                yield return new ValidationResult("Selecciona AULA u OFICINA (exactamente uno)",
                    new[] { nameof(IdAula), nameof(IdOficina) });
        }
    }
}