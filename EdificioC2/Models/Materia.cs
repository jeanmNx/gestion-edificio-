using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EdificioC2.Models
{
    public class Materia
    {
        public int MateriaId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; }

        // La descripción es opcional, así que no lleva [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "Los créditos son obligatorios.")]
        [Range(1, 10, ErrorMessage = "Los créditos deben estar entre 1 y 10.")]
        [Display(Name = "Créditos")]
        public int Creditos { get; set; }

        [Required(ErrorMessage = "El ciclo es obligatorio.")]
        [Range(1, 12, ErrorMessage = "El ciclo debe estar entre 1 y 12.")]
        public int Ciclo { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una carrera.")]
        [Display(Name = "Carrera")]
        public int CarreraId { get; set; }

        // Propiedad extra para mostrar el nombre de la carrera en la lista (Index)
        public string NombreCarrera { get; set; }
    }
}