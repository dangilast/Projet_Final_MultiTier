namespace GestionEtudiantsApp.BLL.Models;

public class NoteDto
{
    public int IdNote { get; set; }
    public int IdEtudiant { get; set; }
    public int IdMatiere { get; set; }
    public string NomMatiere { get; set; } = string.Empty;
    public decimal Valeur { get; set; }
    public string Session { get; set; } = string.Empty;
}
