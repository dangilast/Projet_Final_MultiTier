using GestionEtudiantsApp.BLL.Models;
using GestionEtudiantsApp.DAL;

namespace GestionEtudiantsApp.BLL.Managers;

public class NoteManager
{
    private readonly BulletinDAL _dal;
    public NoteManager(string cs) => _dal = new BulletinDAL(cs);

    public List<NoteDto> ObtenirParEtudiant(int idEtudiant)
    {
        return _dal.Charger().Notes
            .Where(n => n.IdEtudiant == idEtudiant)
            .Select(n => new NoteDto
            {
                IdNote = n.IdNote,
                IdEtudiant = n.IdEtudiant,
                IdMatiere = n.IdMatiere,
                NomMatiere = n.MatieresRow.NomMatiere,
                Valeur = n.Valeur,
                Session = n.Session
            })
            .OrderBy(n => n.NomMatiere)
            .ToList();
    }

    public void Saisir(NoteDto note)
    {
        ValiderValeur(note.Valeur);
        var ds = _dal.Charger();

        // une note par session, pas deux !
        if (ds.Notes.Any(n => n.IdEtudiant == note.IdEtudiant
                           && n.IdMatiere == note.IdMatiere
                           && n.Session == note.Session))
        {
            throw new ValidationException("Cet étudiant a déjà une note dans cette matière pour cette session.");
        }

        var ligne = ds.Notes.NewNotesRow();
        ligne.IdEtudiant = note.IdEtudiant;
        ligne.IdMatiere = note.IdMatiere;
        ligne.Valeur = note.Valeur;
        ligne.Session = note.Session;
        ds.Notes.AddNotesRow(ligne);

        _dal.Sauvegarder(ds.Notes);
    }

    public void Modifier(int idNote, decimal valeur)
    {
        ValiderValeur(valeur);

        var ds = _dal.Charger();
        ds.Notes.FindByIdNote(idNote).Valeur = valeur;
        _dal.Sauvegarder(ds.Notes);
    }

    public void Supprimer(int idNote)
    {
        var ds = _dal.Charger();
        ds.Notes.FindByIdNote(idNote).Delete();
        _dal.Sauvegarder(ds.Notes);
    }

    // note mex => 100
    private static void ValiderValeur(decimal valeur)
    {
        if (valeur < 0 || valeur > 100)
        {
            throw new ValidationException("La note doit être entre 0 et 100.");
        }
    }
}
