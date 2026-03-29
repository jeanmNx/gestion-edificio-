using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace proyectoAulas.Models
{
    public class Docente
    {

        [Required]
    [Display(Name = "Docente")]
    public int DocenteId { get; set; }

    public string NombreDocente { get; set; }

    public int DocentesId { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100)]
    public string Nombre { get; set; }

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
    [StringLength(100)]
    public string Correo { get; set; }

    [Required(ErrorMessage = "La facultad es obligatoria.")]
    [StringLength(100)]
    public string Facultad { get; set; }

    [Required(ErrorMessage = "El código de aula es obligatorio.")]
    [Display(Name = "Código de Aula")]
    [StringLength(10)]
    public string CodigoAula { get; set; }
    }
}