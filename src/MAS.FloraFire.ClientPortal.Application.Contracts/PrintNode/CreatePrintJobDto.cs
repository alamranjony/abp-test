using System.Runtime.Serialization;

namespace MAS.FloraFire.ClientPortal.PrintNode;

public class CreatePrintJobDto
{
    public PrintJobType PrintJobType { get; set; }
    public required string Base64Content { get; set; }
    public string? Title { get; set; }
    public string? Source { get; set; }

    [DataMember(IsRequired = false)]
    public PrintOptions? PrintOptions { get; set; }
}
