using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace proyectoAulas.Models
{
    public class Aula
    {
        public int IdAula { get; set; }

        [Required ] 
        public string CodigoAula { get; set; }

        [Required ]
        public int Piso { get; set; }

        [Required ]
        public int Capacidad { get; set; }
        public string CodigoOficina { get; internal set; }
        public int IdOficina { get; internal set; }
        public string Nombre { get; internal set; }
    }

   
}