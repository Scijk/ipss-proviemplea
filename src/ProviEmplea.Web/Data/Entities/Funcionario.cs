namespace ProviEmplea.Web.Data.Entities;

public sealed class Funcionario
{
    public Guid UserId { get; set; }
    public string Rut { get; set; } = string.Empty;
    public string? Nombres { get; set; }
    public string? Apellidos { get; set; }
    public bool Active { get; set; }

    public User User { get; set; } = null!;
}
