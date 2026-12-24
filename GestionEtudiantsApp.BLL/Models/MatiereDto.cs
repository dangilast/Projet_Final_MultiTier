namespace GestionEtudiantsApp.BLL.Models;

public class MatiereDto
{
    public int IdMatiere { get; set; }
    public string CodeMatiere { get; set; } = string.Empty;
    public string NomMatiere { get; set; } = string.Empty;
    public decimal Coefficient { get; set; }
}
