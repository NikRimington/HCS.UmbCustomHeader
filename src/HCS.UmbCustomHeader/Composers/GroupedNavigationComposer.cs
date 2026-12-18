using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using HCS.UmbCustomHeader.Configuration;
using HCS.UmbCustomHeader.Services;
using Umbraco.Cms.Api.Common.OpenApi;
using Umbraco.Cms.Api.Management.OpenApi;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace HCS.UmbCustomHeader.Composers;

public class GroupedNavigationComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.Configure<GroupedNavigationOptions>(builder.Config.GetSection(Constants.ConfigSectionName));
        builder.Services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IValidateOptions<GroupedNavigationOptions>, GroupedNavigationOptionsValidator>());
        builder.Services.AddSingleton<IGroupedNavigationConfigProvider, GroupedNavigationConfigProvider>();

        builder.AddBackOfficeOpenApiDocument(
            Constants.ApiName,
            document => document
                .WithTitle("Grouped Navigation Backoffice API")
                .WithBackOfficeAuthentication()
                .WithJsonOptions(Umbraco.Cms.Core.Constants.JsonOptionsNames.BackOffice));
    }
}
