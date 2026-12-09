using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shorthand.UmbracoCodeFirst.Backoffice.Cleanup;
using Shorthand.UmbracoCodeFirst.Backoffice.Contracts;
using Shorthand.UmbracoCodeFirst.Backoffice.Models;
using Shorthand.UmbracoCodeFirst.Backoffice.Reconciliation;
using Shorthand.UmbracoCodeFirst.Backoffice.Synchronization;
using Shorthand.UmbracoCodeFirst.Contracts;
using Shorthand.UmbracoCodeFirst.Metadata;
using Umbraco.Cms.Api.Management.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Web.Common.Authorization;

namespace Shorthand.UmbracoCodeFirst.Backoffice.Controllers;

[ApiVersion("1.0")]
[VersionedApiBackOfficeRoute("shorthandumbracocodefirstbackoffice")]
[Authorize(Policy = AuthorizationPolicies.BackOfficeAccess)]
[ApiExplorerSettings(GroupName = Constants.ApiName)]
public class ShorthandUmbracoCodeFirstBackofficeApiController : ShorthandUmbracoCodeFirstBackofficeApiControllerBase {
    [HttpGet("ping")]
    [ProducesResponseType<string>(StatusCodes.Status200OK)]
    public string Ping() => "Pong";

    [HttpGet("status")]
    [ProducesResponseType<CodeFirstStatusResponse>(StatusCodes.Status200OK)]
    public async Task<CodeFirstStatusResponse> StatusAsync(
            [FromServices] ICodeFirstDefinitionRegistry registry,
            [FromServices] ISynchronizationReportStore reportStore,
            [FromServices] IDataTypeService dataTypeService,
            [FromServices] IContentTypeService contentTypeService,
            [FromServices] IMediaTypeService mediaTypeService,
            [FromServices] IMemberTypeService memberTypeService,
            [FromServices] ITemplateService templateService,
            [FromServices] ILanguageService languageService,
            [FromServices] ICodeFirstGeneratedSourceService? generatedSources = null,
            [FromServices] IKeyValueService? keyValueService = null) {
        var dataTypes = (await dataTypeService.GetAllAsync()).ToArray();
        var urls = new Dictionary<(CodeFirstDefinitionKind Kind, string Alias), string>();

        foreach(var definition in registry.Definitions) {
            // Languages are edited by ISO code rather than by key.
            if(definition.Kind == CodeFirstDefinitionKind.Language) {
                if(await languageService.GetAsync(definition.Alias) is { } language) {
                    urls[(definition.Kind, definition.Alias)] =
                        $"/umbraco/section/settings/workspace/language/edit/{Uri.EscapeDataString(language.IsoCode)}";
                }

                continue;
            }

            // Webhooks have no alias in Umbraco; the key is recorded in the key/value store when created.
            if(definition.Kind == CodeFirstDefinitionKind.Webhook) {
                if(Guid.TryParse(keyValueService?.GetValue(CodeFirstWebhookDefinitionStore.OwnershipKey(definition.Alias)), out var webhookKey)) {
                    urls[(definition.Kind, definition.Alias)] =
                        $"/umbraco/section/settings/workspace/webhook/edit/{webhookKey:D}";
                }

                continue;
            }

            var key = definition.Kind switch {
                CodeFirstDefinitionKind.DataType => dataTypes
                    .FirstOrDefault(dataType =>
                        dataType.ConfigurationData.TryGetValue("shorthand.umbraco-codefirst", out var value) &&
                        string.Equals(value as string, definition.Alias, StringComparison.Ordinal))
                    ?.Key,
                CodeFirstDefinitionKind.DocumentType => contentTypeService.Get(definition.Alias)?.Key,
                CodeFirstDefinitionKind.MediaType => mediaTypeService.Get(definition.Alias)?.Key,
                CodeFirstDefinitionKind.MemberType => memberTypeService.Get(definition.Alias)?.Key,
                CodeFirstDefinitionKind.Template => (await templateService.GetAsync(definition.Alias))?.Key,
                _ => null,
            };

            if(key is not null) {
                var path = definition.Kind switch {
                    CodeFirstDefinitionKind.DataType => "data-type",
                    CodeFirstDefinitionKind.MediaType => "media-type",
                    CodeFirstDefinitionKind.MemberType => "member-type",
                    CodeFirstDefinitionKind.Template => "template",
                    _ => "document-type",
                };
                urls[(definition.Kind, definition.Alias)] =
                    $"/umbraco/section/settings/workspace/{path}/edit/{key.Value:D}";
            }
        }

        return CodeFirstStatusMapping.Map(registry, reportStore, urls, generatedSources);
    }

    [HttpGet("generated-source/{id}")]
    [Authorize(Policy = AuthorizationPolicies.SectionAccessSettings)]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    [ProducesResponseType<IReadOnlyList<CodeFirstGeneratedSource>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IReadOnlyList<CodeFirstGeneratedSource>> GeneratedSource(
            string id,
            [FromServices] ICodeFirstGeneratedSourceService generatedSources) {
        var sources = generatedSources.GetSources(id);
        return sources is null ? NotFound() : Ok(sources);
    }

    [HttpGet("cleanup-preview")]
    [ProducesResponseType<CodeFirstCleanupResponse>(StatusCodes.Status200OK)]
    public Task<CodeFirstCleanupResponse> CleanupPreviewAsync(
        [FromServices] ICodeFirstCleanupService cleanupService) =>
        cleanupService.PreviewAsync();

    [HttpGet("reconciliation-preview")]
    [ProducesResponseType<CodeFirstReconciliationPreview>(StatusCodes.Status200OK)]
    public async Task<CodeFirstReconciliationPreview> ReconciliationPreviewAsync(
        [FromServices] ISynchronizationReportStore reportStore,
        [FromServices] ICodeFirstCleanupService cleanupService) =>
        new(reportStore.Current, await cleanupService.PreviewAsync());

    // The dashboard is the only client of this endpoint and always sends the items the user selected, so a
    // selection is required. Removing everything in the preview remains available through
    // ICodeFirstCleanupService.ApplyAsync() for code that wants it.
    [HttpPost("cleanup")]
    [ProducesResponseType<CodeFirstCleanupResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CodeFirstCleanupResult>> CleanupAsync(
        [FromBody] CodeFirstCleanupRequest request,
        [FromServices] ICodeFirstCleanupService cleanupService) {
        if(request?.Keys is null) {
            return BadRequest();
        }

        return await cleanupService.ApplyAsync(request.Keys);
    }
}
