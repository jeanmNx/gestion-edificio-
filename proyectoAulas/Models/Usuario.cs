using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace proyectoAulas.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Clave { get; set; }
        public string Rol { get; set; }
    }
}