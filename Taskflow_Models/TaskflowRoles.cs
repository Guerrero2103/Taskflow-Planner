namespace Taskflow.Models;

/// <summary>Drie actieve rollen; <see cref="Geregistreerd"/> wordt standaard bij registratie toegekend.</summary>
public static class TaskflowRoles
{
    public const string Administrator = "Administrator";
    public const string Medewerker = "Medewerker";
    public const string Geregistreerd = "Geregistreerd";
}
