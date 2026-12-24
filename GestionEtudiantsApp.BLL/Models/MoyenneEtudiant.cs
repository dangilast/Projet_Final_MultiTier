namespace GestionEtudiantsApp.BLL.Models;

public class MoyenneEtudiant
{
    public int IdEtudiant { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public string NomComplet { get; set; } = string.Empty;
    public decimal Moyenne { get; set; }
    public int Rang { get; set; }

    //en bas de 60, ça passe pas
    public string Resultat => Moyenne < 60 ? "Échec" : "Réussite";
}
