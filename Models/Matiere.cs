using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace GESTIONEMIT.Models
{
    public class Matiere
    {
        [Key]
        public int IdMatiere { get; set; }

        public string NomMatiere { get; set; }
    }
}