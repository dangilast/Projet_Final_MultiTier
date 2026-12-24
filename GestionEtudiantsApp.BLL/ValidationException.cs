namespace GestionEtudiantsApp.BLL;

// Façon polie de dire refuse
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message)
    {
    }
}
