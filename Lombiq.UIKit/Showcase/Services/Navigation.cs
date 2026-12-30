using Lombiq.HelpfulLibraries.OrchardCore.Navigation;
using Lombiq.UIKit.Showcase.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;
using OrchardCore.Navigation;

namespace Lombiq.UIKit.Showcase.Services;

public class Navigation : MainMenuNavigationProviderBase
{
    public Navigation(IHttpContextAccessor hca, IStringLocalizer<Navigation> stringLocalizer)
        : base(hca, stringLocalizer)
    {
    }

    protected override void Build(NavigationBuilder builder)
    {
        if (_hca.HttpContext is not { } context) return;

        builder
            .Add(T["UI Kit"], builder => builder
                .Add(T["Showcase"], itemBuilder => itemBuilder
                    .Action<ShowcaseController>(context, controller => controller.Showcase()))
            );
    }
}
