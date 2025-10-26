public class PatientService
{
    private readonly HopitalContext hopitalContext;
    private readonly Patient patient;

    public PatientService()
    {
        this.hopitalContext = new HopitalContext();
        this.patient = new Patient();
    }

    public void AjouterPatient()
    {
        this.hopitalContext.Add(this.patient);
    }

    public List<Patient> RecherchePatient(string numeroSecuriteSociale)
    {
        var recherche = (from hospital in hopitalContext.Patients
                         where hospital.NumeroSecuriteSociale == numeroSecuriteSociale.ToLower()
                         select hospital);
        return recherche.ToList();
    }
}