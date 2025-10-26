using System.ComponentModel.DataAnnotations;

public class RendezVous
{
    [Key]
    private int renderVousId;
    private int medecinId;
    private int patientId;
    private Patient patient;

    private string medicaments;
    private DateTime dateHeure;
    private string motif;
    private Medecin medecin;

    private TypeStatut statut;
    private Ordonance ordonance;





    
    public int PatientId
    {
        get => patientId;
        set => patientId = value;
    }

    public int MedecinId
    {
        get => medecinId;
        set => medecinId = value;
    }
    public int RenderVousId
    {
        get => renderVousId;
        set => renderVousId = value;
    }
    public virtual Ordonance Ordonance
    {
        get => ordonance;
        set => ordonance = value;
    }

    public virtual Medecin Medecin
    {
        get => medecin;
        set => medecin = value;
    }
    public virtual TypeStatut Statut
    {
        get => statut;
        set => statut = value;
    }
    public string Motif
    {
        get => motif;
        set => motif = value;
    }
    public DateTime DateHeure
    {
        get => dateHeure;
        set => dateHeure = value;
    }
    public string Medicaments
    {
        get => medicaments;
        set => medicaments = value;
    }
    public virtual Patient Patient
    {
        get => patient;
        set => patient = value;
    }

    public RendezVous()
    {
        this.patient = new Patient();
        this.medicaments = string.Empty;
        this.motif = string.Empty;
        this.medecin = new Medecin();
        this.ordonance = new Ordonance();
    }
}