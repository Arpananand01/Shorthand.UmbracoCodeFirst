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
/// Creates and updates code-first languages. A language created by code-first is owned and kept in sync.
/// A language that already exists with the same ISO code, such as the installer's <c>en-US</c>, is adopted
/// only when its settings already match the declaration; otherwise it is left unchanged and skipped.
/// Languages are never deleted, and an existing default is never unset: declaring another language as the
/// default moves the default instead.
/// </summary>
internal sealed class CodeFirstLanguageDefinitionStore(
    ILanguageService languageService,
    IKeyValueService keyValueService) : ICodeFirstLanguageDefinitionStore {
    internal const string OwnershipKeyPrefix = "shorthand.umbraco-codefirst:language:";

    public async Task<SynchronizationStatus> ApplyAsync(
            CodeFirstDefinition definition,
            CancellationToken cancellationToken) {
        cancellationToken.ThrowIfCancellationRequested();
        var settings = definition.Language ?? new CodeFirstLanguageSettings();
        var culture = GetCulture(definition.Alias);
        var explicitName = GetExplicitName(definition);
        var ownershipKey = OwnershipKey(culture.Name);

        var existing = await languageService.GetAsync(culture.Name);
        if(existing is null) {
            var created = await languageService.CreateAsync(
                new Language(culture.Name, explicitName ?? culture.EnglishName) {
                    IsDefault = settings.IsDefault,
                    IsMandatory = settings.IsMandatory,
                    FallbackIsoCode = settings.FallbackIsoCode,
                },
                UmbracoConstants.Security.SuperUserKey);
            if(!created.Success) {
                throw new InvalidOperationException($"Could not create language '{definition.Alias}': {created.Status}.");
            }

            keyValueService.SetValue(ownershipKey, OwnershipValue(created.Result));
            return SynchronizationStatus.Created;
        }

        var owned = string.Equals(keyValueService.GetValue(ownershipKey), OwnershipValue(existing), StringComparison.Ordinal);
        if(!owned && !CanAdopt(existing, settings, explicitName)) {
            return SynchronizationStatus.Skipped;
        }

        var changed = false;

        // Without an explicit name the name is only chosen on creation: the culture's English name comes from
        // the host's globalization data, which can differ between servers sharing one database.
        if(explicitName is not null && !string.Equals(existing.CultureName, explicitName, StringComparison.Ordinal)) {
            existing.CultureName = explicitName;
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

        if(changed) {
            var updated = await languageService.UpdateAsync(existing, UmbracoConstants.Security.SuperUserKey);
            if(!updated.Success) {
                throw new InvalidOperationException($"Could not update language '{definition.Alias}': {updated.Status}.");
            }
        }

        if(!owned) {
            keyValueService.SetValue(ownershipKey, OwnershipValue(existing));
        }

        return changed ? SynchronizationStatus.Updated : SynchronizationStatus.Unchanged;
    }

    /// <summary>
    /// Gets the language's display name. The generator uses the ISO code as the name when none is
    /// given; the culture's English name is shown then.
    /// </summary>
    internal static string GetDisplayName(CodeFirstDefinition definition, CultureInfo? culture = null) {
        if(GetExplicitName(definition) is { } explicitName) {
            return explicitName;
        }

        try {
            culture ??= CultureInfo.GetCultureInfo(definition.Alias);
        } catch(CultureNotFoundException) {
            return definition.Name;
        }

        return string.IsNullOrEmpty(culture.Name) ? definition.Name : culture.EnglishName;
    }

    internal static string OwnershipKey(string isoCode) => OwnershipKeyPrefix + isoCode.ToLowerInvariant();

    // A language nobody declared in code is only taken over when nothing about it would change apart from
    // becoming the default, so a language set up by hand keeps its name, fallback and mandatory setting.
    private static bool CanAdopt(ILanguage existing, CodeFirstLanguageSettings settings, string? explicitName) =>
        existing.IsMandatory == settings.IsMandatory
        && string.Equals(existing.FallbackIsoCode, settings.FallbackIsoCode, StringComparison.OrdinalIgnoreCase)
        && (explicitName is null || string.Equals(existing.CultureName, explicitName, StringComparison.Ordinal));

    private static string? GetExplicitName(CodeFirstDefinition definition) =>
        string.IsNullOrWhiteSpace(definition.Name)
        || string.Equals(definition.Name, definition.Alias, StringComparison.OrdinalIgnoreCase)
            ? null
            : definition.Name;

    private static string OwnershipValue(ILanguage language) => language.Id.ToString(CultureInfo.InvariantCulture);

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
