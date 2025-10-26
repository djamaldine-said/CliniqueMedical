using System.Globalization;

public class DossierMedical
{
    private int dossierMedicalId;
    private Patient? patient;
    private string antecedents;
    private string allergies;
    private string groupeSanguin;
    private int patientId;

    public int DossierMedicalId
    {
        get => dossierMedicalId;
        set => dossierMedicalId = value;
    }
    public int PatientId
    {
        get => patientId;
        set => patientId = value;
    }
    public string GroupeSanguin
    {
        get => groupeSanguin;
        set => groupeSanguin = value;
    }
    public string Allergies
    {
        get => allergies;
        set => allergies = value;

    }
    public string Antecedents
    {
        get => antecedents;
        set => antecedents = value;
    }
    public virtual Patient? Patient
    {
        get => patient;
        set => patient = value;
    }

    public DossierMedical()
    {
        this.antecedents = string.Empty;
        this.allergies = string.Empty;
        this.groupeSanguin = string.Empty;
    }
}