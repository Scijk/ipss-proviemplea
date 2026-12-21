using System.Text.Json.Serialization;

namespace ProviEmplea.Web.Contracts.Admin;

public sealed class UpdateTalentHiredRequest
{
    [JsonPropertyName("contratado")]
    public bool Hired { get; init; }
}
