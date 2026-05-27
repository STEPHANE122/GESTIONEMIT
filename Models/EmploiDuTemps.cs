using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GESTIONEMIT.Models
{
    public class EmploiDuTemps
    {
        [Key]
        public int IdEmploi { get; set; }

        public DateTime DateCours { get; set; }

        public TimeSpan HeureDebut { get; set; }

        public TimeSpan HeureFin { get; set; }

        [ForeignKey("Salle")]
        public int IdSalle { get; set; }

        public virtual Salle Salle { get; set; }

        [ForeignKey("Enseignant")]
        public int IdEnseignant { get; set; }

        public virtual Enseignant Enseignant { get; set; }

        [ForeignKey("Matiere")]
        public int IdMatiere { get; set; }

        public virtual Matiere Matiere { get; set; }
    }
}