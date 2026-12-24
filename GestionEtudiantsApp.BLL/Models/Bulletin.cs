namespace GestionEtudiantsApp.BLL.Models;

public class Bulletin
{
    public string Matricule { get; set; } = string.Empty;
    public string NomComplet { get; set; } = string.Empty;
    public string Groupe { get; set; } = string.Empty;
    public string Session { get; set; } = string.Empty;
    public List<LigneBulletin> Lignes { get; set; } = new List<LigneBulletin>();

    public decimal Moyenne { get; set; }
    public int Rang { get; set; }
    public string Resultat { get; set; } = string.Empty;
    public decimal MoyenneGroupe { get; set; }
}
