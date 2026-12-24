namespace GestionEtudiantsApp.UI;

// Le département des couleurs et affichage
//It's gotta look perfect!
public static class Affichage
{
    public static void Couleur(string texte, ConsoleColor couleur)
    {
        Console.ForegroundColor = couleur;
        Console.WriteLine(texte);
        Console.ResetColor();
    }

    public static void Titre(string texte)
    {
        Console.Clear();
        Couleur(new string('═', 70), ConsoleColor.Cyan);
        Couleur("  " + texte, ConsoleColor.Cyan);
        Couleur(new string('═', 70), ConsoleColor.Cyan);
    }

    public static void Entete(string texte)
    {
        Console.WriteLine();
        Couleur(texte, ConsoleColor.Yellow);
        Couleur(new string('─', texte.Length), ConsoleColor.DarkGray);
    }

    public static void Succes(string message) => Couleur("✔ " + message, ConsoleColor.Green);

    public static void Erreur(string message) => Couleur("✘ " + message, ConsoleColor.Red);

    // Vert = on fête, rouge = on étudie :(
    public static void Resultat(string texte, string resultat)
    {
        Couleur(texte, resultat == "Échec" ? ConsoleColor.Red : ConsoleColor.Green);
    }

    // Nom trop long? Done!
    public static string Tronquer(string texte, int max)
    {
        return texte.Length <= max ? texte.PadRight(max) : texte.Substring(0, max - 1) + "…";
    }
}
