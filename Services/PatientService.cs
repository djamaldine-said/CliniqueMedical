using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

public class PatientService
{
    private readonly HopitalContext hopitalContext;

    // Contructeur : on accepte un contexte injecté pour faciliter les tests/DI,
    // sinon on crée un context par défaut.
    public PatientService(HopitalContext? context = null)
    {
        this.hopitalContext = context ?? new HopitalContext();
    }

    /// <summary>
    /// Ajoute un patient à la base et renvoie l'entité ajoutée (avec clé générée).
    /// </summary>
    public async Task<Patient> AjouterPatientAsync(Patient nouveauPatient)
    {
        if (nouveauPatient == null)
            throw new ArgumentNullException(nameof(nouveauPatient));

        await hopitalContext.Patients.AddAsync(nouveauPatient);
        await hopitalContext.SaveChangesAsync();
        return nouveauPatient;
    }

    /// <summary>
    /// Recherche les patients par numéro de sécurité sociale (comparaison insensible à la casse).
    /// </summary>
    public async Task<List<Patient>> RecherchePatientAsync(string numeroSecuriteSociale)
    {
        if (string.IsNullOrWhiteSpace(numeroSecuriteSociale))
            return new List<Patient>();

        var normalized = Regex.Replace(numeroSecuriteSociale.Trim(), @"[\s\-]","");
          return await hopitalContext.Patients
            .Where(p => p.NumeroSecuriteSociale.Replace(" ", "").Replace("-", "") == normalized)
            .AsNoTracking()
            .ToListAsync();
}

// Méthode de validation avec Regex
private bool EstNumeroSecuriteSocialeValide(string numero)
{
    if (string.IsNullOrWhiteSpace(numero) || numero.Length != 15)
        return false;

    // Regex pour valider le format NIR (Numéro INSEE)
    var regex = new Regex(@"^[12][0-9]{2}(0[1-9]|1[0-2])(0[1-9]|[1-9][0-9]|2[AB])[0-9]{3}[0-9]{3}[0-9]{2}$");
    return regex.IsMatch(numero);

    }

    /// <summary>
    /// Récupère l'historique (dossiers médicaux) pour un patient donné.
    /// Si la relation est 1-1, il est préférable d'utiliser une variante qui retourne
    /// un seul DossierMedical (ou null). Ici on renvoie une liste pour garder
    /// la signature précédente si vous avez plusieurs enregistrements.
    /// </summary>
    public async Task<List<DossierMedical>> ObtenirHistoriqueAsync(int patientId)
    {
        if (patientId <= 0)
            throw new ArgumentException("Identifiant patient incorrect", nameof(patientId));

        return await hopitalContext.DossierMedicaux
            .AsNoTracking()
            .Where(d => d.PatientId == patientId)
            .Include(d => d.Patient) // inclure le patient si besoin
            .ToListAsync();
    }
}