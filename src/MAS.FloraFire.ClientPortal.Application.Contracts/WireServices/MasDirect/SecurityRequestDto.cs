namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

public class SecurityRequestDto
{
    public required string Username { get; set; }
    public required string Password { get; set; }
    public required string MasDirectId { get; set; }
}
