using GestionEtudiantsApp.BLL.Models;
using GestionEtudiantsApp.DAL;

namespace GestionEtudiantsApp.BLL;

// Normale = premier essai. Rattrapage = on garde la meilleure des deux notes
public class BulletinService
{
    private readonly BulletinDAL _dal;
    public BulletinService(string cs) => _dal = new BulletinDAL(cs);

    #region Bulletin et classement

    public Bulletin? ObtenirBulletin(int idEtudiant, string session)
    {
        var ds = _dal.Charger();
        var etudiant = ds.Etudiants.FindByIdEtudiant(idEtudiant);

        if (etudiant == null)
        {
            return null;
        }

        var bulletin = new Bulletin
        {
            Matricule = etudiant.Matricule,
            NomComplet = etudiant.Prenom + " " + etudiant.Nom,
            Groupe = etudiant.Groupe,
            Session = session,
            Lignes = LignesRequete(ds, idEtudiant, session)
        };

        // Pas de note ? Pas dans le classement
        var classement = ObtenirClassement(etudiant.Groupe, session);
        var resultat = classement.FirstOrDefault(c => c.IdEtudiant == idEtudiant);

        if (resultat != null)
        {
            bulletin.Moyenne = resultat.Moyenne;
            bulletin.Rang = resultat.Rang;
            bulletin.Resultat = resultat.Resultat;
            bulletin.MoyenneGroupe = classement.Average(c => c.Moyenne);
        }

        return bulletin;
    }

    public List<MoyenneEtudiant> ObtenirClassement(string groupe, string session)
    {
        var ds = _dal.Charger();
        var classement = new List<MoyenneEtudiant>();

        foreach (var e in ds.Etudiants.Where(e => e.Groupe == groupe))
        {
            var lignes = LignesMethode(ds, e.IdEtudiant, session);
            decimal sommeCoef = lignes.Sum(l => l.Coefficient);

            // Diviser par zéro .. nope
            if (sommeCoef == 0)
            {
                continue;
            }

            //La fameuse moyenne pondérée
            decimal moyenne = lignes.Sum(l => l.Valeur * l.Coefficient) / sommeCoef;

            classement.Add(new MoyenneEtudiant
            {
                IdEtudiant = e.IdEtudiant,
                Matricule = e.Matricule,
                NomComplet = e.Prenom + " " + e.Nom,
                Moyenne = Math.Round(moyenne, 2, MidpointRounding.AwayFromZero)
            });
        }

        //On compte ceux qui sont meilleurs que Brandon, +1
        foreach (var e in classement)
        {
            e.Rang = 1 + classement.Count(x => x.Moyenne > e.Moyenne);
        }

        return classement.OrderBy(e => e.Rang).ToList();
    }

    #endregion

    #region LINQ dans les deux syntaxes

    // Version QUERY
    private static List<LigneBulletin> LignesRequete(BulletinDataSet ds, int idEtudiant, string session)
    {
        return (from n in ds.Notes
                join m in ds.Matieres on n.IdMatiere equals m.IdMatiere
                where n.IdEtudiant == idEtudiant && (session == "Rattrapage" || n.Session == "Normale")
                orderby m.NomMatiere, n.Valeur descending
                group new LigneBulletin
                {
                    NomMatiere = m.NomMatiere,
                    Coefficient = m.Coefficient,
                    Valeur = n.Valeur,
                    Session = n.Session
                } by m.IdMatiere into g
                select g.First()).ToList();   // la meilleure est en haut, on la prend
    }

    // Version METHOD (même résultat, avec plus de points)
    private static List<LigneBulletin> LignesMethode(BulletinDataSet ds, int idEtudiant, string session)
    {
        return ds.Notes
            .Where(n => n.IdEtudiant == idEtudiant && (session == "Rattrapage" || n.Session == "Normale"))
            .Join(ds.Matieres, n => n.IdMatiere, m => m.IdMatiere, (n, m) => new { n, m })
            .OrderBy(x => x.m.NomMatiere)
            .ThenByDescending(x => x.n.Valeur)
            .GroupBy(x => x.m.IdMatiere, x => new LigneBulletin
            {
                NomMatiere = x.m.NomMatiere,
                Coefficient = x.m.Coefficient,
                Valeur = x.n.Valeur,
                Session = x.n.Session
            })
            .Select(g => g.First())
            .ToList();
    }

    // Ceux qui auraient dû étudier (Brandon en PHP), en QUERY
    public List<MoyenneEtudiant> ObtenirEchecsRequete(string groupe, string session)
    {
        return (from e in ObtenirClassement(groupe, session)
                where e.Moyenne < 60
                orderby e.Moyenne
                select e).ToList();
    }

    // Pareil mais en METHOD
    public List<MoyenneEtudiant> ObtenirEchecs(string groupe, string session)
    {
        return ObtenirClassement(groupe, session)
            .Where(e => e.Moyenne < 60)
            .OrderBy(e => e.Moyenne)
            .ToList();
    }

    // QUERY - Meilleures notes
    public List<MeilleureNote> ObtenirMeilleuresNotesRequete(string groupe, string session)
    {
        return (from n in _dal.Charger().Notes
                where n.EtudiantsRow.Groupe == groupe && (session == "Rattrapage" || n.Session == "Normale")
                group n.Valeur by n.MatieresRow.NomMatiere into g
                orderby g.Key
                select new MeilleureNote { NomMatiere = g.Key, Valeur = g.Max() }).ToList();
    }

    // METHOD - Meilleures note
    public List<MeilleureNote> ObtenirMeilleuresNotes(string groupe, string session)
    {
        return _dal.Charger().Notes
            .Where(n => n.EtudiantsRow.Groupe == groupe && (session == "Rattrapage" || n.Session == "Normale"))
            .GroupBy(n => n.MatieresRow.NomMatiere, n => n.Valeur)
            .OrderBy(g => g.Key)
            .Select(g => new MeilleureNote { NomMatiere = g.Key, Valeur = g.Max() })
            .ToList();
    }

    #endregion

    #region Export CSV

    //Note: c'est beaucoup plus simple que je pensais. Vive les exports.
    public string ExporterCsv(Bulletin b)
    {
        string csv = $"Étudiant;{b.NomComplet}\nMatricule;{b.Matricule}\nGroupe;{b.Groupe}\nSession;{b.Session}\n\n";

        csv += "Matière;Coefficient;Note;Session\n";
        foreach (var l in b.Lignes)
        {
            csv += $"{l.NomMatiere};{l.Coefficient:0.00};{l.Valeur:0.00};{l.Session}\n";
        }

        csv += $"\nMoyenne;{b.Moyenne:0.00}\nRésultat;{b.Resultat}\nRang;{b.Rang}\nMoyenne du groupe;{b.MoyenneGroupe:0.00}\n";
        return csv;
    }

    #endregion
}
