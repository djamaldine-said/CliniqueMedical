using Microsoft.EntityFrameworkCore;

public class RendezVousServices
{
    private readonly HopitalContext context;
    private readonly RendezVous rendezVous;

    public RendezVousServices()
    {
        context = new HopitalContext();
        rendezVous = new RendezVous();
    }

    public async Task<List<RendezVous>> PrendreRendezVous( int patientId)
    {
        if (context.RendezVous == null)
        {
            throw new Exception("impopssible de prendre un Rendez vous");
        }

        return await context.RendezVous
            .Where(r => r.PatientId == patientId)
            .Include(r => r.Medecin)
            .Include(r => r.Ordonance)
            .OrderBy(r => r.DateHeure)
            .ToListAsync();
    }
    public async Task<List<RendezVous>> AnnulerRendezVous(int patientId)
    {
        // Cette méthode annule (marque ANNULLER) tous les rendez‑vous planifiés
        // du patient identifié par patientId, puis renvoie la liste mise à jour.
        if (context.RendezVous == null)
        {
            throw new Exception("Impossible d'annuler les rendez-vous : jeu de données introuvable.");
        }

        // Récupérer les rendez‑vous planifiés uniquement
        var rdvsAPlanifier = await context.RendezVous
            .Where(r => r.PatientId == patientId && r.Statut == TypeStatut.PLANIFIE)
            .ToListAsync();

        if (rdvsAPlanifier.Count == 0)
        {
            // Rien à annuler — retourner la liste actuelle (vide ou existante)
            return await context.RendezVous
                .Where(r => r.PatientId == patientId)
                .Include(r => r.Medecin)
                .Include(r => r.Ordonance)
                .OrderBy(r => r.DateHeure)
                .ToListAsync();
        }

        // Marquer comme annulé
        foreach (var rdv in rdvsAPlanifier)
        {
            rdv.Statut = TypeStatut.ANNULLER;
            context.RendezVous.Update(rdv);
        }

        await context.SaveChangesAsync();

        // Retourner la liste mise à jour des rendez‑vous du patient
        return await context.RendezVous
            .Where(r => r.PatientId == patientId)
            .Include(r => r.Medecin)
            .Include(r => r.Ordonance)
            .OrderBy(r => r.DateHeure)
            .ToListAsync();
        
    }
}