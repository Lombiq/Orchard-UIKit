using Microsoft.AspNetCore.Mvc.Localization;
using OrchardCore.DisplayManagement;

namespace Lombiq.UIKit.Models;

public class BootstrapAccordionItem
{
    public required LocalizedHtmlString Title { get; set; }
    public required IShape Shape { get; set; }
}
