using System;
using MAS.FloraFire.ClientPortal.Values;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.PrintNode;

public class PrinterSetupDto : EntityDto<Guid>
{
    public PrintJobType PrintJobType { get; set; }
    public Guid? OrderPrinterId { get; set; }
    public string? OrderTray { get; set; }
    public Guid? ThreePanelCardPrinterId { get; set; }
    public string? ThreePanelCardTray { get; set; }
    public Guid? FourPanelCardPrinterId { get; set; }
    public string? FourPanelCardTray { get; set; }
    public Guid? AllInOneCardPrinterId { get; set; }
    public string? AllInOneCardTray { get; set; }
    public PrinterOverrideType PrinterOverrideType { get; set; }
    public Guid? ValueId { get; set; }
    public ValueDto? Value { get; set; }
    public Guid StoreId { get; set; }
}
