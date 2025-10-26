public class Ordonance
{
    private int ordonanceId;
    private RendezVous rendezVous;
    private string antecedents;
    private string posologie;

    private int? rendezVousId;

    public int OrdonanceId
    {
        get => ordonanceId;
        set => ordonanceId = value;
    }

    public int? RenderVousId
    {
        get => rendezVousId;
        set => rendezVousId = value;
    }
    public string Posologie
    {
        get => posologie;
        set => posologie = value;
    }

    public string Antecedents
    {
        get => antecedents;
        set => antecedents = value;
    }
    public virtual RendezVous RendezVous
    {
        get => rendezVous;
        set => rendezVous = value;
    }

    public Ordonance()
    {
        this.antecedents = string.Empty;
        this.posologie = string.Empty;
        this.rendezVous = new RendezVous();
    }
}