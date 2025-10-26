public class Utilisateur
{
    private int utilisateurId;
    private string login;
    private string motDePasseHashe;
    private TypeRole role;

    public int UtilisateurId
    {
        get => utilisateurId;
        set => utilisateurId = value;
    }

    public TypeRole Role
    {
        get => role;
        set => role = value;
    }
    public string MotDePasseHashe
    {
        get => motDePasseHashe;
        set => motDePasseHashe = value;
    }
    public string Login
    {
        get => login;
        set => login = value;
    }

    public Utilisateur()
    {
        this.login = string.Empty;
        this.motDePasseHashe = string.Empty;
    }
}