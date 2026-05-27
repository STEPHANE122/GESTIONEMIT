using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace GESTIONEMIT.Models
{
    public class Enseignant
    {
        [Key]
        public int IdEnseignant { get; set; }

        public string Nom { get; set; }

        public string Prenom { get; set; }

        public string Email { get; set; }
    }
}