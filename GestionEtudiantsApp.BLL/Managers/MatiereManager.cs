using GestionEtudiantsApp.BLL.Models;
using GestionEtudiantsApp.DAL;

namespace GestionEtudiantsApp.BLL.Managers;

public class MatiereManager
{
    private readonly BulletinDAL _dal;
    public MatiereManager(string cs) => _dal = new BulletinDAL(cs);

    public List<MatiereDto> ObtenirTous()
    {
        return _dal.Charger().Matieres
            .OrderBy(m => m.NomMatiere)
            .Select(m => new MatiereDto
            {
                IdMatiere = m.IdMatiere,
                CodeMatiere = m.CodeMatiere,
                NomMatiere = m.NomMatiere,
                Coefficient = m.Coefficient
            })
            .ToList();
    }

    public MatiereDto? ObtenirParId(int id) => ObtenirTous().FirstOrDefault(m => m.IdMatiere == id);

    public void Ajouter(MatiereDto m)
    {
        Valider(m);

        var ds = _dal.Charger();
        var ligne = ds.Matieres.NewMatieresRow();
        ligne.CodeMatiere = m.CodeMatiere;
        ligne.NomMatiere = m.NomMatiere;
        ligne.Coefficient = m.Coefficient;
        ds.Matieres.AddMatieresRow(ligne);

        _dal.Sauvegarder(ds.Matieres);
    }

    public void Modifier(MatiereDto m)
    {
        Valider(m);

        var ds = _dal.Charger();
        var ligne = ds.Matieres.FindByIdMatiere(m.IdMatiere);
        ligne.CodeMatiere = m.CodeMatiere;
        ligne.NomMatiere = m.NomMatiere;
        ligne.Coefficient = m.Coefficient;

        _dal.Sauvegarder(ds.Matieres);
    }

    public void Supprimer(int id)
    {
        var ds = _dal.Charger();

        // Pas touche si des notes trainent encore dedans
        if (ds.Notes.Any(n => n.IdMatiere == id))
        {
            throw new ValidationException("Impossible : cette matière a des notes.");
        }

        ds.Matieres.FindByIdMatiere(id).Delete();
        _dal.Sauvegarder(ds.Matieres);
    }

    private void Valider(MatiereDto m)
    {
        if (m.CodeMatiere == "" || m.NomMatiere == "")
        {
            throw new ValidationException("Tous les champs sont obligatoires.");
        }

        //valide que la matiere n'est pas a 0
        if (m.Coefficient <= 0 || m.Coefficient > 99.99m)
        {
            throw new ValidationException("Le coefficient doit être plus grand que 0 et d'au plus 99,99.");
        }

        if (ObtenirTous().Any(x => x.IdMatiere != m.IdMatiere
                                && x.CodeMatiere.Equals(m.CodeMatiere, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ValidationException("Ce code existe déjà.");
        }
    }
}
