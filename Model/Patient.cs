public class Patient
{
    private int patientId;
    private string nom;
    private string prenom;
    private string numeroSecuriteSociale;
    private string telephone;
    private string adresse;
    private DossierMedical dossierMedical;
    private ICollection<RendezVous> rendezVous;

    private string email;

    public string Email
    {
        get => email;
        set => email = value;
    }
    

    public int PatientId
    {
        get => patientId;
        set => patientId = value;
    }

    public virtual ICollection<RendezVous> RendezVous
    {
        get => rendezVous;
        set => rendezVous = new List<RendezVous>();
    }
    public virtual DossierMedical DossierMedical
    {
        get => dossierMedical;
        set => dossierMedical = value;
    }
    public string Adresse
    {
        get => adresse;
        set => adresse = value;
    }
    public string Telephone
    {
        get => telephone;
        set => telephone = value;
    }
    public string NumeroSecuriteSociale
    {
        get => numeroSecuriteSociale;
        set => numeroSecuriteSociale = value;
    }
    private DateOnly dateNaissance;
    public DateOnly DateNaissance
    {
        get => dateNaissance;
        set => dateNaissance = value;
    }
    public string Prenom
    {
        get => prenom;
        set => prenom = value;
    }
    public string Nom
    {
        get => nom;
        set => nom = value;
    }

    public Patient()
    {
        this.numeroSecuriteSociale = string.Empty;
        this.nom = string.Empty;
        this.prenom = string.Empty;
        this.telephone = string.Empty;
        this.adresse = string.Empty;
        this.email = string.Empty;
        this.dossierMedical = new DossierMedical();
        this.rendezVous = new List<RendezVous>();
    }
    
}