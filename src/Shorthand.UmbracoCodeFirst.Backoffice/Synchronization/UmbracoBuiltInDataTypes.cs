using Guids = Umbraco.Cms.Core.Constants.DataTypes.Guids;

namespace Shorthand.UmbracoCodeFirst.Backoffice.Synchronization;

/// <summary>
/// The Data Types the Umbraco installer creates, identified by their well-known keys. A code-first Data Type
/// that shares a name with one of these is still created, next to it.
/// </summary>
internal static class UmbracoBuiltInDataTypes {
    private static readonly HashSet<Guid> _keys = [
        Guids.ApprovedColorGuid,
        Guids.CheckboxGuid,
        Guids.CheckboxListGuid,
        Guids.ContentPickerGuid,
        Guids.DatePickerGuid,
        Guids.DatePickerWithTimeGuid,
        Guids.DateTimePickerWithTimeZoneGuid,
        Guids.DropdownGuid,
        Guids.DropdownMultipleGuid,
        Guids.ImageCropperGuid,
        Guids.LabelBigIntGuid,
        Guid.Parse(Guids.LabelBytes),
        Guids.LabelDateTimeGuid,
        Guids.LabelDecimalGuid,
        Guids.LabelIntGuid,
        Guid.Parse(Guids.LabelPixels),
        Guids.LabelStringGuid,
        Guids.LabelTimeGuid,
        Guids.ListViewContentGuid,
        Guids.ListViewMediaGuid,
        Guids.MediaPicker3Guid,
        Guids.MediaPicker3MultipleGuid,
        Guids.MediaPicker3MultipleImagesGuid,
        Guids.MediaPicker3SingleImageGuid,
        Guids.MemberPickerGuid,
        Guids.NumericGuid,
        Guids.RadioboxGuid,
        Guids.RelatedLinksGuid,
        Guids.RichtextEditorGuid,
        Guids.TagsGuid,
        Guids.TextareaGuid,
        Guids.TextstringGuid,
        Guids.UploadArticleGuid,
        Guids.UploadAudioGuid,
        Guids.UploadGuid,
        Guids.UploadVectorGraphicsGuid,
        Guids.UploadVideoGuid,
    ];

    public static IReadOnlyCollection<Guid> Keys => _keys;

    public static bool IsBuiltIn(Guid key) => _keys.Contains(key);
}
