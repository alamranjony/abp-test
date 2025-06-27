namespace MAS.FloraFire.ClientPortal.TermsCodes;

public class CreateUpdateTermsCodeDto
{
    public required string Code { get; set; }
    public string? Description { get; set; }
    public int NetDueDays { get; set; }
    public int AgingBucket { get; set; }
    public double LateChargePercentage { get; set; }
    public decimal MinimumLateChargeAmount { get; set; }
    public string? LateChargeStatementDescription { get; set; }
}
