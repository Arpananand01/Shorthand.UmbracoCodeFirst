using System.Globalization;
using Shorthand.UmbracoCodeFirst.Metadata;
using Shorthand.UmbracoCodeFirst.Synchronization;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;

namespace Shorthand.UmbracoCodeFirst.Backoffice.Synchronization;

internal interface ICodeFirstLanguageDefinitionStore {
    Task<SynchronizationStatus> ApplyAsync(CodeFirstDefinition definition, CancellationToken cancellationToken);
}

/// <summary>
/// Creates and updates code-first languages. A language that already exists with the same ISO code, such
/// as the installer's <c>en-US</c>, is adopted. Languages are never deleted, and an existing default is
/// never unset: declaring another language as the default moves the default instead.
/// </summary>
internal sealed class CodeFirstLanguageDefinitionStore(ILanguageService languageService) : ICodeFirstLanguageDefinitionStore {
    public async Task<SynchronizationStatus> ApplyAsync(
            CodeFirstDefinition definition,
            CancellationToken cancellationToken) {
        cancellationToken.ThrowIfCancellationRequested();
        var settings = definition.Language ?? new CodeFirstLanguageSettings();
        var culture = GetCulture(definition.Alias);

        var cultureName = GetDisplayName(definition, culture);

        var existing = await languageService.GetAsync(culture.Name);
        if(existing is null) {
            var created = await languageService.CreateAsync(
                new Language(culture.Name, cultureName) {
                    IsDefault = settings.IsDefault,
                    IsMandatory = settings.IsMandatory,
                    FallbackIsoCode = settings.FallbackIsoCode,
                },
                UmbracoConstants.Security.SuperUserKey);
            if(!created.Success) {
                throw new InvalidOperationException($"Could not create language '{definition.Alias}': {created.Status}.");
            }

            return SynchronizationStatus.Created;
        }

        var changed = false;
        if(!string.Equals(existing.CultureName, cultureName, StringComparison.Ordinal)) {
            existing.CultureName = cultureName;
            changed = true;
        }

        if(settings.IsDefault && !existing.IsDefault) {
            existing.IsDefault = true;
            changed = true;
        }

        if(existing.IsMandatory != settings.IsMandatory) {
            existing.IsMandatory = settings.IsMandatory;
            changed = true;
        }

        if(!string.Equals(existing.FallbackIsoCode, settings.FallbackIsoCode, StringComparison.OrdinalIgnoreCase)) {
            existing.FallbackIsoCode = settings.FallbackIsoCode;
            changed = true;
        }

        if(!changed) {
            return SynchronizationStatus.Unchanged;
        }

        var updated = await languageService.UpdateAsync(existing, UmbracoConstants.Security.SuperUserKey);
        if(!updated.Success) {
            throw new InvalidOperationException($"Could not update language '{definition.Alias}': {updated.Status}.");
        }

        return SynchronizationStatus.Updated;
    }

    /// <summary>
    /// Gets the language's display name. The generator uses the ISO code as the name when none is
    /// given; the culture's English name is shown then.
    /// </summary>
    internal static string GetDisplayName(CodeFirstDefinition definition, CultureInfo? culture = null) {
        if(!string.Equals(definition.Name, definition.Alias, StringComparison.OrdinalIgnoreCase)) {
            return definition.Name;
        }

        try {
            culture ??= CultureInfo.GetCultureInfo(definition.Alias);
        } catch(CultureNotFoundException) {
            return definition.Name;
        }

        return string.IsNullOrEmpty(culture.Name) ? definition.Name : culture.EnglishName;
    }

    private static CultureInfo GetCulture(string isoCode) {
        CultureInfo culture;
        try {
            culture = CultureInfo.GetCultureInfo(isoCode);
        } catch(CultureNotFoundException exception) {
            throw new InvalidOperationException($"'{isoCode}' is not a known culture ISO code.", exception);
        }

        if(culture.CultureTypes.HasFlag(CultureTypes.UserCustomCulture) || string.IsNullOrEmpty(culture.Name)) {
            throw new InvalidOperationException($"'{isoCode}' is not a known culture ISO code.");
        }

        return culture;
    }
}
