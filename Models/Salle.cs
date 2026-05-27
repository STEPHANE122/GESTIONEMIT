using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace GESTIONEMIT.Models
{
    public class Salle
    {
        public int Id { get; set; }

        [Required]
        public string CodeSalle { get; set; }

        public string Bloc { get; set; }

        public int Capacite { get; set; }

        public bool Disponible { get; set; }
    }
}