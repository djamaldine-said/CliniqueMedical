public class Medecin
{
    private int medecinId;
    private string nom;
    private string prenom;

    private string numeroRPPS;

    private ICollection<RendezVous> rendezVous;

    private string specialite;
    private string telephone;

    public string Telephone
    {
        get => telephone;
        set => telephone = value;
    }

    private string email;

    public string Email
    {
        get => email;
        set => email = value;
    }


    public string Specialite
    {
        get => specialite;
        set => specialite = value;
    }

    public int MedecinId
    {
        get => medecinId;
        set => medecinId = value;
    }

    public virtual ICollection<RendezVous> RendezVous
    {
        get => rendezVous;
        set => rendezVous = value;
    }

    public string NumeroRPPS
    {
        get => numeroRPPS;
        set => numeroRPPS = value;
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

    public Medecin()
    {
        this.nom = string.Empty;
        this.prenom = string.Empty;
        this.numeroRPPS = string.Empty;
        this.specialite = string.Empty;
        this.telephone = string.Empty;
        this.email = string.Empty;
        this.rendezVous = new List<RendezVous>();   

    }

}