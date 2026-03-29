using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace proyectoAulas.Models
{
    public class Oficina
    {
        [Key]
        public int IdOficina { get; set; }

        [Required]
        [StringLength(10)]
        public string CodigoOficina { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        public int Piso { get; set; }
    }
}