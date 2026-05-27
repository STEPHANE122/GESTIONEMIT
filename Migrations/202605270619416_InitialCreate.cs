namespace GESTIONEMIT.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.EmploiDuTemps",
                c => new
                    {
                        IdEmploi = c.Int(nullable: false, identity: true),
                        DateCours = c.DateTime(nullable: false),
                        HeureDebut = c.Time(nullable: false, precision: 7),
                        HeureFin = c.Time(nullable: false, precision: 7),
                        IdSalle = c.Int(nullable: false),
                        IdEnseignant = c.Int(nullable: false),
                        IdMatiere = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IdEmploi)
                .ForeignKey("dbo.Enseignants", t => t.IdEnseignant, cascadeDelete: true)
                .ForeignKey("dbo.Matieres", t => t.IdMatiere, cascadeDelete: true)
                .ForeignKey("dbo.Salles", t => t.IdSalle, cascadeDelete: true)
                .Index(t => t.IdSalle)
                .Index(t => t.IdEnseignant)
                .Index(t => t.IdMatiere);
            
            CreateTable(
                "dbo.Enseignants",
                c => new
                    {
                        IdEnseignant = c.Int(nullable: false, identity: true),
                        Nom = c.String(),
                        Prenom = c.String(),
                        Email = c.String(),
                    })
                .PrimaryKey(t => t.IdEnseignant);
            
            CreateTable(
                "dbo.Matieres",
                c => new
                    {
                        IdMatiere = c.Int(nullable: false, identity: true),
                        NomMatiere = c.String(),
                    })
                .PrimaryKey(t => t.IdMatiere);
            
            CreateTable(
                "dbo.Salles",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CodeSalle = c.String(nullable: false),
                        Bloc = c.String(),
                        Capacite = c.Int(nullable: false),
                        Disponible = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.EmploiDuTemps", "IdSalle", "dbo.Salles");
            DropForeignKey("dbo.EmploiDuTemps", "IdMatiere", "dbo.Matieres");
            DropForeignKey("dbo.EmploiDuTemps", "IdEnseignant", "dbo.Enseignants");
            DropIndex("dbo.EmploiDuTemps", new[] { "IdMatiere" });
            DropIndex("dbo.EmploiDuTemps", new[] { "IdEnseignant" });
            DropIndex("dbo.EmploiDuTemps", new[] { "IdSalle" });
            DropTable("dbo.Salles");
            DropTable("dbo.Matieres");
            DropTable("dbo.Enseignants");
            DropTable("dbo.EmploiDuTemps");
        }
    }
}
