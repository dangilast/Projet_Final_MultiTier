using System.Globalization;
using System.Text;
using GestionEtudiantsApp.BLL;
using GestionEtudiantsApp.BLL.Managers;
using GestionEtudiantsApp.BLL.Models;
using Microsoft.Extensions.Configuration;

namespace GestionEtudiantsApp.UI;

internal class Program
{
    #region Démarrage et menu

    private static EtudiantManager _etudiants = null!;
    private static MatiereManager _matieres = null!;
    private static NoteManager _notes = null!;
    private static BulletinService _bulletins = null!;

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        if (OperatingSystem.IsWindows()) Console.InputEncoding = Encoding.Unicode;   // sinon les accents marchent pô.
        CultureInfo.CurrentCulture = new CultureInfo("fr-CA");                       // ceci a été débugé avec IA.

        // L'adresse de la base est cachée dans appsettings.json (je sais où ça se trouve)
        string cs = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build()
            .GetConnectionString("BulletinDB")!;

        _etudiants = new EtudiantManager(cs);
        _matieres = new MatiereManager(cs);
        _notes = new NoteManager(cs);
        _bulletins = new BulletinService(cs);

        while (true)
        {
            AfficherMenu();
            string choix = LireTexte("Votre choix");
            if (choix == "0") return;

            try
            {
                switch (choix)
                {
                    case "1": RechercherEtudiants(); break;
                    case "2": AjouterEtudiant(); break;
                    case "3": ModifierEtudiant(); break;
                    case "4": SupprimerEtudiant(); break;
                    case "5": AfficherMatieres(); break;
                    case "6": AjouterMatiere(); break;
                    case "7": ModifierMatiere(); break;
                    case "8": SupprimerMatiere(); break;
                    case "9": AfficherNotes(ChoisirEtudiant()); break;
                    case "10": AjouterNote(); break;
                    case "11": ModifierNote(); break;
                    case "12": SupprimerNote(); break;
                    case "13": AfficherBulletin(); break;
                    case "14": AfficherClassement(); break;
                    default: Affichage.Erreur("Choix invalide."); break;
                }
            }
            catch (Exception ex)
            {
                Affichage.Erreur(ex.Message);   // exception pour Brandon qui ne sait pas comment utiliser le programme
            }

            Console.Write("\nAppuyez sur Entrée pour continuer...");
            Console.ReadLine();
        }
    }

    private static void AfficherMenu()
    {
        Affichage.Titre("GESTION DES BULLETINS");
        Affichage.Entete($"{"ÉTUDIANTS",-22} {"MATIÈRES",-22} {"NOTES",-22}");
        Console.WriteLine($"{" 1 - Rechercher",-22} {" 5 - Afficher",-22} {" 9 - Afficher",-22}");
        Console.WriteLine($"{" 2 - Ajouter",-22} {" 6 - Ajouter",-22} {"10 - Ajouter",-22}");
        Console.WriteLine($"{" 3 - Modifier",-22} {" 7 - Modifier",-22} {"11 - Modifier",-22}");
        Console.WriteLine($"{" 4 - Supprimer",-22} {" 8 - Supprimer",-22} {"12 - Supprimer",-22}");
        Affichage.Entete($"{"BULLETINS",-68}");
        Console.WriteLine("13 - Bulletin d'un étudiant");
        Console.WriteLine("14 - Classement d'un groupe");
        Console.WriteLine(" 0 - Quitter\n");
    }

    #endregion

    #region Étudiants

    private static void AfficherEtudiants(List<EtudiantDto> etudiants)
    {
        Affichage.Entete($"{"Id",4} │ {"Matricule",-10} │ {"Nom",-18} │ {"Prénom",-18} │ {"Groupe",-8}");
        foreach (var e in etudiants)
        {
            Console.WriteLine($"{e.IdEtudiant,4} │ {Affichage.Tronquer(e.Matricule, 10)} │ {Affichage.Tronquer(e.Nom, 18)} │ {Affichage.Tronquer(e.Prenom, 18)} │ {e.Groupe,-8}");
        }
        Console.WriteLine();
    }

    private static EtudiantDto ChoisirEtudiant()
    {
        AfficherEtudiants(_etudiants.ObtenirTous());
        return _etudiants.ObtenirParId(LireEntier("Id de l'étudiant"))
            ?? throw new ValidationException("Étudiant introuvable.");
    }

    private static void RechercherEtudiants()
    {
        AfficherEtudiants(_etudiants.Rechercher(LireTexte("Mot à chercher (Enter = tous)")));
    }

    private static void AjouterEtudiant()
    {
        _etudiants.Ajouter(new EtudiantDto
        {
            Matricule = LireTexte("Matricule"),
            Nom = LireTexte("Nom"),
            Prenom = LireTexte("Prénom"),
            Groupe = LireTexte("Groupe")
        });
        Affichage.Succes("Étudiant ajouté.");
    }

    private static void ModifierEtudiant()
    {
        EtudiantDto e = ChoisirEtudiant();
        Console.WriteLine("Enter = garder la valeur entre crochets.");
        e.Matricule = LireTexte("Matricule", e.Matricule);
        e.Nom = LireTexte("Nom", e.Nom);
        e.Prenom = LireTexte("Prénom", e.Prenom);
        e.Groupe = LireTexte("Groupe", e.Groupe);

        _etudiants.Modifier(e);
        Affichage.Succes("Étudiant modifié.");
    }

    private static void SupprimerEtudiant()
    {
        EtudiantDto e = ChoisirEtudiant();
        if (Confirmer($"Supprimer {e.Prenom} {e.Nom} et toutes ses notes ?"))
        {
            _etudiants.Supprimer(e.IdEtudiant);
            Affichage.Succes("Étudiant supprimé.");
        }
    }

    #endregion

    #region Matières

    private static void AfficherMatieres()
    {
        Affichage.Entete($"{"Id",4} │ {"Code",-10} │ {"Matière",-30} │ {"Coefficient",11}");
        foreach (var m in _matieres.ObtenirTous())
        {
            Console.WriteLine($"{m.IdMatiere,4} │ {Affichage.Tronquer(m.CodeMatiere, 10)} │ {Affichage.Tronquer(m.NomMatiere, 30)} │ {m.Coefficient,11:0.00}");
        }
        Console.WriteLine();
    }

    private static MatiereDto ChoisirMatiere()
    {
        AfficherMatieres();
        return _matieres.ObtenirParId(LireEntier("Id de la matière"))
            ?? throw new ValidationException("Matière introuvable.");
    }

    private static void AjouterMatiere()
    {
        _matieres.Ajouter(new MatiereDto
        {
            CodeMatiere = LireTexte("Code"),
            NomMatiere = LireTexte("Nom"),
            Coefficient = LireDecimal("Coefficient")
        });
        Affichage.Succes("Matière ajoutée.");
    }

    private static void ModifierMatiere()
    {
        MatiereDto m = ChoisirMatiere();
        Console.WriteLine("Enter = garder la valeur entre crochets.");
        m.CodeMatiere = LireTexte("Code", m.CodeMatiere);
        m.NomMatiere = LireTexte("Nom", m.NomMatiere);
        m.Coefficient = LireDecimal("Nouveau coefficient");

        _matieres.Modifier(m);
        Affichage.Succes("Matière modifiée.");
    }

    private static void SupprimerMatiere()
    {
        MatiereDto m = ChoisirMatiere();
        if (Confirmer($"Supprimer {m.NomMatiere} ?"))
        {
            _matieres.Supprimer(m.IdMatiere);
            Affichage.Succes("Matière supprimée.");
        }
    }

    #endregion

    #region Notes

    private static void AfficherNotes(EtudiantDto e)
    {
        Affichage.Entete($"{"Id",4} │ {"Matière",-30} │ {"Session",-10} │ {"Note",6}");
        foreach (var n in _notes.ObtenirParEtudiant(e.IdEtudiant))
        {
            Console.WriteLine($"{n.IdNote,4} │ {Affichage.Tronquer(n.NomMatiere, 30)} │ {n.Session,-10} │ {n.Valeur,6:0.00}");
        }
        Console.WriteLine();
    }

    private static NoteDto ChoisirNote()
    {
        EtudiantDto e = ChoisirEtudiant();
        AfficherNotes(e);
        int id = LireEntier("Id de la note");
        return _notes.ObtenirParEtudiant(e.IdEtudiant).FirstOrDefault(n => n.IdNote == id)
            ?? throw new ValidationException("Cette note n'est pas dans la liste.");
    }

    private static void AjouterNote()
    {
        _notes.Saisir(new NoteDto
        {
            IdEtudiant = ChoisirEtudiant().IdEtudiant,
            IdMatiere = ChoisirMatiere().IdMatiere,
            Session = LireSession(),
            Valeur = LireDecimal("Note sur 100")
        });
        Affichage.Succes("Note ajoutée.");
    }

    private static void ModifierNote()
    {
        NoteDto n = ChoisirNote();
        _notes.Modifier(n.IdNote, LireDecimal("Nouvelle note"));
        Affichage.Succes("Note modifiée.");
    }

    private static void SupprimerNote()
    {
        NoteDto n = ChoisirNote();
        if (Confirmer($"Supprimer la note en {n.NomMatiere} ({n.Session}) ?"))
        {
            _notes.Supprimer(n.IdNote);
            Affichage.Succes("Note supprimée.");
        }
    }

    #endregion

    #region Bulletin et classement

    private static void AfficherBulletin()
    {
        EtudiantDto e = ChoisirEtudiant();
        Bulletin b = _bulletins.ObtenirBulletin(e.IdEtudiant, LireSession())!;

        Affichage.Titre($"BULLETIN DE {b.NomComplet} ({b.Matricule})");
        Console.WriteLine($"Groupe {b.Groupe}, session {b.Session}");

        if (b.Lignes.Count == 0)
        {
            Affichage.Erreur("Aucune note pour cette session.");
            return;
        }

        Affichage.Entete($"{"Matière",-30} │ {"Coefficient",11} │ {"Note",6} │ {"Session",-10}");
        foreach (var l in b.Lignes)
        {
            Console.WriteLine($"{Affichage.Tronquer(l.NomMatiere, 30)} │ {l.Coefficient,11:0.00} │ {l.Valeur,6:0.00} │ {l.Session,-10}");
        }

        Console.WriteLine();
        Affichage.Resultat($"{"Moyenne",-18} : {b.Moyenne,6:0.00}  {b.Resultat}", b.Resultat);
        Console.WriteLine($"{"Rang",-18} : {b.Rang,6}");
        Console.WriteLine($"{"Moyenne du groupe",-18} : {b.MoyenneGroupe,6:0.00}\n");

        if (Confirmer("Exporter en CSV ?"))
        {
            string chemin = Path.Combine(AppContext.BaseDirectory, $"Bulletin_{b.Matricule}.csv");
            File.WriteAllText(chemin, _bulletins.ExporterCsv(b), Encoding.UTF8);
            Affichage.Succes("Fichier créé : " + chemin);
        }
    }

    private static void AfficherClassement()
    {
        string groupe = LireTexte("Groupe (ex. 104)");
        string session = LireSession();

        List<MoyenneEtudiant> classement = _bulletins.ObtenirClassement(groupe, session);
        if (classement.Count == 0)
        {
            Affichage.Erreur("Aucune note pour ce groupe.");
            return;
        }

        Affichage.Titre($"CLASSEMENT DU GROUPE {groupe}, session {session}");
        AfficherMoyennes(classement);

        Console.WriteLine("\nÉTUDIANTS EN ÉCHEC");
        AfficherMoyennes(_bulletins.ObtenirEchecs(groupe, session));

        Console.WriteLine("\nMEILLEURE NOTE PAR MATIÈRE");
        Affichage.Entete($"{"Matière",-30} │ {"Note",6}");
        foreach (var m in _bulletins.ObtenirMeilleuresNotes(groupe, session))
        {
            Console.WriteLine($"{Affichage.Tronquer(m.NomMatiere, 30)} │ {m.Valeur,6:0.00}");
        }
    }

    private static void AfficherMoyennes(List<MoyenneEtudiant> moyennes)
    {
        Affichage.Entete($"{"Rang",4} │ {"Matricule",-10} │ {"Nom",-25} │ {"Moyenne",7} │ {"Résultat",-8}");
        foreach (var e in moyennes)
        {
            Affichage.Resultat($"{e.Rang,4} │ {Affichage.Tronquer(e.Matricule, 10)} │ {Affichage.Tronquer(e.NomComplet, 25)} │ {e.Moyenne,7:0.00} │ {e.Resultat,-8}", e.Resultat);
        }
    }

    #endregion

    #region Saisie au clavier

    private static string LireTexte(string message)
    {
        Console.Write(message + " : ");
        return (Console.ReadLine() ?? "").Trim();
    }

    // Entrée = TOUCHE PAS
    private static string LireTexte(string message, string actuel)
    {
        string texte = LireTexte($"{message} [{actuel}]");
        return texte == "" ? actuel : texte;
    }

    private static int LireEntier(string message)
    {
        int valeur;
        while (!int.TryParse(LireTexte(message), out valeur))
        {
            Affichage.Erreur("Nombre invalide, recommencez.");
        }
        return valeur;
    }

    // Point ou virgule, on ne juge pas
    //j'avais fait planter le projets a cause d'une virgule
    private static decimal LireDecimal(string message)
    {
        decimal valeur;
        while (!decimal.TryParse(LireTexte(message).Replace('.', ','), out valeur))
        {
            Affichage.Erreur("Nombre invalide, recommencez.");
        }
        return valeur;
    }

    private static string LireSession()
    {
        int choix = LireEntier("Session (1 = Normale, 2 = Rattrapage)");
        while (choix != 1 && choix != 2)
        {
            choix = LireEntier("Tapez 1 ou 2");
        }
        return choix == 1 ? "Normale" : "Rattrapage";
    }

    private static bool Confirmer(string question) => LireTexte(question + " (o/n)").ToLower() == "o";

    #endregion
}
