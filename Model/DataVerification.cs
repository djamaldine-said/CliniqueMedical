using Microsoft.EntityFrameworkCore;

public static class DataVerification
{
    public static void VerifierDonnees()
    {
        using (var context = new HopitalContext())
        {
            Console.WriteLine("\n=== Vérification des données ===\n");

            // Vérifier les Médecins
            Console.WriteLine("=== Médecins ===");
            var medecins = context.Medecins.ToList();
            foreach (var medecin in medecins)
            {
                Console.WriteLine($"Médecin: {medecin.Prenom} {medecin.Nom}");
                Console.WriteLine($"Spécialité: {medecin.Specialite}");
                Console.WriteLine($"Contact: {medecin.Email} - {medecin.Telephone}\n");
            }

            // Vérifier les Patients et leurs Dossiers Médicaux
            Console.WriteLine("=== Patients et Dossiers Médicaux ===");
            var patients = context.Patients.Include(p => p.DossierMedical).ToList();
            foreach (var patient in patients)
            {
                Console.WriteLine($"Patient: {patient.Prenom} {patient.Nom}");
                Console.WriteLine($"Contact: {patient.Email} - {patient.Telephone}");
                
                if (patient.DossierMedical != null)
                {
                    Console.WriteLine("Dossier Médical:");
                    Console.WriteLine($"- Groupe Sanguin: {patient.DossierMedical.GroupeSanguin}");
                    Console.WriteLine($"- Allergies: {patient.DossierMedical.Allergies}");
                    Console.WriteLine($"- Antécédents: {patient.DossierMedical.Antecedents}\n");
                }
                else
                {
                    Console.WriteLine("Pas de dossier médical associé\n");
                }
            }

            // Vérifier les Rendez-vous
            Console.WriteLine("=== Rendez-vous ===");
            var rendezVous = context.RendezVous
                .Include(r => r.Patient)
                .Include(r => r.Medecin)
                .ToList();
            
            foreach (var rdv in rendezVous)
            {
                Console.WriteLine($"RDV ID: {rdv.RenderVousId}");
                Console.WriteLine($"Patient: {rdv.Patient?.Prenom} {rdv.Patient?.Nom}");
                Console.WriteLine($"Médecin: {rdv.Medecin?.Prenom} {rdv.Medecin?.Nom}\n");
            }
        }
    }
}