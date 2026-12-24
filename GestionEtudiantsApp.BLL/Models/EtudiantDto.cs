namespace GestionEtudiantsApp.BLL.Models;

public class EtudiantDto
{
    public int IdEtudiant { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Groupe { get; set; } = string.Empty;
}
