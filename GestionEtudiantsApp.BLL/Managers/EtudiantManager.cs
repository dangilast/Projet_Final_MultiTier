using GestionEtudiantsApp.BLL.Models;
using GestionEtudiantsApp.DAL;

namespace GestionEtudiantsApp.BLL.Managers;

public class EtudiantManager
{
    private readonly BulletinDAL _dal;
    public EtudiantManager(string cs) => _dal = new BulletinDAL(cs);

    public List<EtudiantDto> ObtenirTous()
    {
        return _dal.Charger().Etudiants
            .OrderBy(e => e.Nom)
            .Select(e => new EtudiantDto
            {
                IdEtudiant = e.IdEtudiant,
                Matricule = e.Matricule,
                Nom = e.Nom,
                Prenom = e.Prenom,
                Groupe = e.Groupe
            })
            .ToList();
    }

    public List<EtudiantDto> Rechercher(string mot)
    {
        return ObtenirTous()
            .Where(e => e.Matricule.Contains(mot, StringComparison.OrdinalIgnoreCase)
                     || e.Nom.Contains(mot, StringComparison.OrdinalIgnoreCase)
                     || e.Prenom.Contains(mot, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public EtudiantDto? ObtenirParId(int id) => ObtenirTous().FirstOrDefault(e => e.IdEtudiant == id);

    public void Ajouter(EtudiantDto e)
    {
        Valider(e);

        var ds = _dal.Charger();
        var ligne = ds.Etudiants.NewEtudiantsRow();
        ligne.Matricule = e.Matricule;
        ligne.Nom = e.Nom;
        ligne.Prenom = e.Prenom;
        ligne.Groupe = e.Groupe;
        ds.Etudiants.AddEtudiantsRow(ligne);

        _dal.Sauvegarder(ds.Etudiants);
    }

    public void Modifier(EtudiantDto e)
    {
        Valider(e);

        var ds = _dal.Charger();
        var ligne = ds.Etudiants.FindByIdEtudiant(e.IdEtudiant);
        ligne.Matricule = e.Matricule;
        ligne.Nom = e.Nom;
        ligne.Prenom = e.Prenom;
        ligne.Groupe = e.Groupe;

        _dal.Sauvegarder(ds.Etudiants);
    }

    // Ses notes partent avec, la base s'en occupe
    public void Supprimer(int id)
    {
        var ds = _dal.Charger();
        ds.Etudiants.FindByIdEtudiant(id).Delete();
        _dal.Sauvegarder(ds.Etudiants);
    }

    private void Valider(EtudiantDto e)
    {
        if (e.Matricule == "" || e.Nom == "" || e.Prenom == "" || e.Groupe == "")
        {
            throw new ValidationException("Tous les champs sont obligatoires.");
        }

        // deux personnes, un matricule ? Nope
        if (ObtenirTous().Any(x => x.IdEtudiant != e.IdEtudiant
                                && x.Matricule.Equals(e.Matricule, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ValidationException("Ce matricule existe déjà.");
        }
    }
}
