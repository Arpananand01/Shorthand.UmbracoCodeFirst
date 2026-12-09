using System.Text;
using Umbraco.Cms.Core.IO;
using Umbraco.Cms.Core.Models;

namespace Shorthand.UmbracoCodeFirst.Backoffice.Synchronization;

internal sealed class CodeFirstTemplateViewHelper(
    IViewHelper inner,
    ICodeFirstTemplatePaths paths) : IViewHelper {
    public bool ViewExists(ITemplate template) =>
        paths.GetPathForSave(template) is { } path ? paths.Views.FileExists(path) : inner.ViewExists(template);

    public string GetFileContents(ITemplate template) =>
        paths.GetPathForSave(template) is { } path ? Read(path) : inner.GetFileContents(template);

    public string CreateView(ITemplate template, bool overWrite = false) {
        if(paths.GetPathForSave(template) is { } path) {
            return Read(path);
        }

        // Umbraco would write the trimmed content back with a byte order mark; the code-first view is the source.
        if(template is CodeFirstNewTemplate { IsCreating: true }
            && paths.GetRootPathForSave(template) is { } rootPath
            && paths.Views.FileExists(rootPath)) {
            return Read(rootPath);
        }

        return inner.CreateView(template, overWrite);
    }

    public string? UpdateViewFile(ITemplate template, string? currentAlias = null) {
        if(currentAlias is not null && !string.Equals(currentAlias, template.Alias, StringComparison.Ordinal)
            && paths.GetVerifiedPath(currentAlias) is not null) {
            throw new InvalidOperationException($"The code-first template '{currentAlias}' cannot be renamed in Umbraco.");
        }

        var path = paths.GetPathForSave(template);
        var exists = true;
        if(path is null && (currentAlias is null || string.Equals(currentAlias, template.Alias, StringComparison.Ordinal))
            && paths.GetRootPathForSave(template) is { } rootPath) {
            // A root view is read and written by Umbraco itself, which could have lost it in the meantime.
            path = rootPath;
            exists = paths.Views.FileExists(rootPath);
        }

        if(path is null) {
            return inner.UpdateViewFile(template, currentAlias);
        }

        // Written without a byte order mark, and only when the content changed, so the view on disk stays as authored.
        var content = template.Content ?? string.Empty;
        if(!exists || !string.Equals(Read(path), content, StringComparison.Ordinal)) {
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));
            paths.Views.AddFile(path, stream, true);
        }

        return content;
    }

    public string ViewPath(string alias) => paths.GetVerifiedPath(alias) ?? inner.ViewPath(alias);

    private string Read(string path) {
        using var reader = new StreamReader(paths.Views.OpenFile(path), Encoding.UTF8, true);
        return reader.ReadToEnd();
    }
}
