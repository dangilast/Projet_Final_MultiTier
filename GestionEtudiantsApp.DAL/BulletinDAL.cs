using System.Data;
using Microsoft.Data.SqlClient;

namespace GestionEtudiantsApp.DAL;

public class BulletinDAL
{
    private readonly string _cs;
    public BulletinDAL(string cs) => _cs = cs;

    // On ramène toute la base en mémoire
    public BulletinDataSet Charger()
    {
        var ds = new BulletinDataSet();
        using var cn = new SqlConnection(_cs);

        // Les parents avant les enfants - Watch out pour l'ordre.
        new SqlDataAdapter("SELECT * FROM Etudiants", cn).Fill(ds.Etudiants);
        new SqlDataAdapter("SELECT * FROM Matieres", cn).Fill(ds.Matieres);
        new SqlDataAdapter("SELECT * FROM Notes", cn).Fill(ds.Notes);

        return ds;
    }

    public void Sauvegarder(DataTable table)
    {
        using var cn = new SqlConnection(_cs);
        using var adaptateur = new SqlDataAdapter("SELECT * FROM " + table.TableName, cn);

        // Lui, il écrit les INSERT, UPDATE et DELETE à notre place. Merci chef !
        using var builder = new SqlCommandBuilder(adaptateur);

        adaptateur.Update(table);
    }
}
