using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // DatabaseInitializer.Initialize();
            // DatabaseInitializer.SeedData();
            
            // // Vérifier les données insérées
            // DataVerification.VerifierDonnees();
        
            
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Une erreur s'est produite : {ex.Message}");
            Console.WriteLine($"StackTrace : {ex.StackTrace}");
        }
    }
}
