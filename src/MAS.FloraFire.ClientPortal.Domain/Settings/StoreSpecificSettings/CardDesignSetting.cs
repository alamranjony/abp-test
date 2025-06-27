using System;
using System.ComponentModel.DataAnnotations;
using MAS.FloraFire.ClientPortal.Recipients;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Settings.StoreSpecificSettings;

public class CardDesignSetting : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public double TemplateWidth { get; set; }
    public double TemplateHeight { get; set; }

    [MaxLength(500)]
    public string PreviewCardMessage { get; set; } = string.Empty;

    [MaxLength(500)]
    public string PreviewRecipientName { get; set; } = string.Empty;
    public OccasionCode OccasionType { get; set; }
    public bool IsCardMessage { get; set; }
    public bool IsRecipient { get; set; }
    public bool IsOccasion { get; set; }
    public FontFamilyType CardFontFamily { get; set; }
    public FontStyleType CardFontStyle { get; set; }
    public double CardMessageLeftMargin { get; set; }
    public double CardMessageTopMargin { get; set; }
    public double CardMessageWidth { get; set; }
    public int CardFontSize { get; set; }
    public string CardMessageTextColor { get; set; } = string.Empty;
    public double CardLineHeight { get; set; }
    public FontFamilyType RecipientFontFamily { get; set; }
    public FontStyleType RecipientFontStyle { get; set; }
    public double RecipientLeftMargin { get; set; }
    public double RecipientTopMargin { get; set; }
    public double RecipientWidth { get; set; }
    public int RecipientFontSize { get; set; }
    public string RecipientTextColor { get; set; } = string.Empty;
    public FontFamilyType OccasionFontFamily { get; set; }
    public FontStyleType OccasionFontStyle { get; set; }
    public double OccasionLeftMargin { get; set; }
    public double OccasionTopMargin { get; set; }
    public double OccasionWidth { get; set; }
    public int OccasionFontSize { get; set; }
    public string OccasionTextColor { get; set; } = string.Empty;
    public required Guid StoreId { get; set; }
    public Guid? TenantId { get; set; }
}
