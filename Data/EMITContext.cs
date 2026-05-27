using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using GESTIONEMIT.Models;

namespace GESTIONEMIT.Data
{
    public class EMITContext : DbContext
    {
        public EMITContext() : base("DefaultConnection")
        {

        }

        public DbSet<Salle> Salles { get; set; }
        public DbSet<Enseignant> Enseignants { get; set; }
        public DbSet<Matiere> Matieres { get; set; }
        public DbSet<EmploiDuTemps> EmploiDuTemps { get; set; }
    }
}