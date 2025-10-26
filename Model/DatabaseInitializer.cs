using Microsoft.EntityFrameworkCore;

public static class DatabaseInitializer
{
    public static void Initialize()
    {
        using (var context = new HopitalContext())
        {
            context.Database.Migrate();
        }
    }


    public static void SeedData()
    {
        using (var context = new HopitalContext())
        {
            // Vérifier si la base est déjà peuplée
            if (!context.Patients.Any())
            {
                // Ajouter des données d'exemple
                var medecin = new Medecin
                {
                    Nom = "Martin",
                    Prenom = "Sophie",
                    Specialite = "Cardiologie",
                    Telephone = "01 23 45 67 89",
                    Email = "s.martin@hopital.fr"
                };
                
                var patient = new Patient
                {
                    Nom = "Dupont",
                    Prenom = "Jean",
                    DateNaissance = new DateOnly(1980, 5, 15),
                    Telephone = "06 12 34 56 78",
                    Email = "jean.dupont@email.com",
                    DossierMedical = new DossierMedical
                    {
                        GroupeSanguin = "A+",
                        Allergies = "Pénicilline",
                        Antecedents = "Asthme dans l'enfance"
                    }
                };
                
                context.Medecins.Add(medecin);
                context.Patients.Add(patient);
                context.SaveChanges();
                
                // Créer un rendez-vous
                var rdv = new RendezVous
                {
                    DateHeure = DateTime.Now.AddDays(7),
                    Motif = "Consultation cardiaque",
                    Statut = TypeStatut.PLANIFIE,
                    PatientId = patient.PatientId,
                    MedecinId = medecin.MedecinId
                };
                
                context.RendezVous.Add(rdv);
                context.SaveChanges();
            }
        }
    }
    
}