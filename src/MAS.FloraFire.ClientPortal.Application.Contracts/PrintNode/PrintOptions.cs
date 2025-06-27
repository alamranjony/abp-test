using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.PrintNode;

[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
public class PrintOptions
{
    /// <summary>
    /// The name of one of the paper trays or output bins reported by the printer capability property bins.
    /// </summary>
    [JsonProperty("bin")]
    public string? Bin { get; set; }

    /// <summary>
    /// Enables print copy collation when printing multiple copies.
    /// If this option is not specified the printer default is used.
    /// </summary>
    [JsonProperty("collate")]
    public bool? Collate { get; set; }

    /// <summary>
    /// Set this to false for grayscale printing. This option only takes effect on Windows,
    /// with the default printing backend of the PrintNode Client set to Engine6.
    /// If this option is not specified the printer default is used.
    /// </summary>
    [JsonProperty("color")]
    public bool? Color { get; set; } = true;

    /// <summary>
    /// Positive integer. Default 1. The number of copies to be printed.
    /// Maximum value as reported by the printer capability property copies.
    /// </summary>
    [JsonProperty("copies")]
    public int? Copies { get; set; } = 1;

    /// <summary>
    /// The dpi setting to use for this print job.
    /// Allowed values are those reported by the printer capability property dpis.
    /// </summary>
    [JsonProperty("dpi")]
    public string? Dpi { get; set; }

    /// <summary>
    /// One of 'long-edge' or 'short-edge' for two-sided printing along the long-edge (portrait)
    /// or the short edge (landscape) respectively, or 'one-sided' for single-side printing.
    /// If this option is not specified the printer default is used.
    /// </summary>
    [JsonProperty("duplex")]
    public string? Duplex { get; set; }

    /// <summary>
    /// Set this to true to automatically fit the document to the page.
    /// In Windows, this option is only supported when using the Engine6 printing backend.
    /// </summary>
    [JsonProperty("fit_to_page")]
    public bool? FitToPage { get; set; }

    /// <summary>
    /// The name of the medium to use for this print job.
    /// This must be one of the values reported by the printer capability property medias.
    /// Some printers on macOS/OS X ignore this setting unless the bin (paper tray) option is also set.
    /// </summary>
    [JsonProperty("media")]
    public string? Media { get; set; }

    /// <summary>
    /// macOS/OS X only. Allows support for printing multiple pages per physical sheet of paper.
    /// Default 1. This must be one of the values reported by the printer capability property nup.
    /// </summary>
    [JsonProperty("nup")]
    public int? Nup { get; set; } = 1;

    /// <summary>
    /// A set of pages to print from a PDF. The format is the same as the one commonly used
    /// in print dialogs in applications. Examples: "1,3", "-5", "-", "1,3-"
    /// </summary>
    [JsonProperty("pages")]
    public string? Pages { get; set; }

    /// <summary>
    /// The name of the paper size to use. This must be one of the keys in the object
    /// returned by the printer capability property papers.
    /// </summary>
    [JsonProperty("paper")]
    public string? Paper { get; set; }

    /// <summary>
    /// One of 0, 90, 180 or 270. This sets the rotation angle of each page in the print.
    /// 0 for portrait, 90 for landscape, 180 for inverted portrait and 270 for inverted landscape.
    /// </summary>
    [JsonProperty("rotate")]
    public int? Rotate { get; set; }
}
