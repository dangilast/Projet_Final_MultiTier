namespace GestionEtudiantsApp.BLL.Models;

public class LigneBulletin
{
    public string NomMatiere { get; set; } = string.Empty;
    public decimal Coefficient { get; set; }
    public decimal Valeur { get; set; }
    public string Session { get; set; } = string.Empty;
}
