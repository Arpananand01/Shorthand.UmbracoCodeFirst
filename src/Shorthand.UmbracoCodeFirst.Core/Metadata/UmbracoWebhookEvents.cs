namespace Shorthand.UmbracoCodeFirst.Metadata;

/// <summary>
/// The aliases of Umbraco's built-in webhook events, for <c>UCFWebhook.Events</c>. They mirror
/// <c>Umbraco.Cms.Core.Constants.WebhookEvents.Aliases</c> so declarations do not need an Umbraco reference.
/// </summary>
/// <remarks>
/// <para>
/// Only the content publish, unpublish and delete, media save and delete, and element publish, unpublish and delete
/// events are registered by default. Any other event only fires once the site registers it with Umbraco's
/// webhook event collection, <c>builder.WebhookEvents()</c>, in a composer.
/// </para>
/// <para>
/// The events of one webhook must share an event type: content, element, media or other. Only some content,
/// element and media events can be limited to content types; their documentation says so.
/// </para>
/// </remarks>
public static class UmbracoWebhookEvents {
    /// <summary>A content event: content deleted versions.</summary>
    public const string ContentDeletedVersions = "Umbraco.ContentDeletedVersions";

    /// <summary>A content event: content saved blueprint. Can be limited to content types.</summary>
    public const string ContentSavedBlueprint = "Umbraco.ContentSavedBlueprint";

    /// <summary>A content event: content deleted blueprint. Can be limited to content types.</summary>
    public const string ContentDeletedBlueprint = "Umbraco.ContentDeletedBlueprint";

    /// <summary>A content event: content moved to recycle bin.</summary>
    public const string ContentMovedToRecycleBin = "Umbraco.ContentMovedToRecycleBin";

    /// <summary>A content event: content sorted.</summary>
    public const string ContentSorted = "Umbraco.ContentSorted";

    /// <summary>A content event: content moved.</summary>
    public const string ContentMoved = "Umbraco.ContentMoved";

    /// <summary>A content event: content copied.</summary>
    public const string ContentCopied = "Umbraco.ContentCopied";

    /// <summary>A content event: content emptied recycle bin. Can be limited to content types.</summary>
    public const string ContentEmptiedRecycleBin = "Umbraco.ContentEmptiedRecycleBin";

    /// <summary>A content event: content rolled back. Can be limited to content types.</summary>
    public const string ContentRolledBack = "Umbraco.ContentRolledBack";

    /// <summary>A content event: content saved. Can be limited to content types.</summary>
    public const string ContentSaved = "Umbraco.ContentSaved";

    /// <summary>A content event: content publish. Registered by default. Can be limited to content types.</summary>
    public const string ContentPublish = "Umbraco.ContentPublish";

    /// <summary>A content event: content delete. Registered by default. Can be limited to content types.</summary>
    public const string ContentDelete = "Umbraco.ContentDelete";

    /// <summary>A content event: content unpublish. Registered by default. Can be limited to content types.</summary>
    public const string ContentUnpublish = "Umbraco.ContentUnpublish";

    /// <summary>An element event: element saved. Can be limited to content types.</summary>
    public const string ElementSaved = "Umbraco.ElementSaved";

    /// <summary>An element event: element publish. Registered by default. Can be limited to content types.</summary>
    public const string ElementPublish = "Umbraco.ElementPublish";

    /// <summary>An element event: element delete. Registered by default. Can be limited to content types.</summary>
    public const string ElementDelete = "Umbraco.ElementDelete";

    /// <summary>An element event: element unpublish. Registered by default. Can be limited to content types.</summary>
    public const string ElementUnpublish = "Umbraco.ElementUnpublish";

    /// <summary>An element event: element copied.</summary>
    public const string ElementCopied = "Umbraco.ElementCopied";

    /// <summary>An element event: element moved.</summary>
    public const string ElementMoved = "Umbraco.ElementMoved";

    /// <summary>An element event: element moved to recycle bin.</summary>
    public const string ElementMovedToRecycleBin = "Umbraco.ElementMovedToRecycleBin";

    /// <summary>An element event: element emptied recycle bin.</summary>
    public const string ElementEmptiedRecycleBin = "Umbraco.ElementEmptiedRecycleBin";

    /// <summary>An element event: element rolled back. Can be limited to content types.</summary>
    public const string ElementRolledBack = "Umbraco.ElementRolledBack";

    /// <summary>An element event: element deleted versions.</summary>
    public const string ElementDeletedVersions = "Umbraco.ElementDeletedVersions";

    /// <summary>A media event: media delete. Registered by default. Can be limited to content types.</summary>
    public const string MediaDelete = "Umbraco.MediaDelete";

    /// <summary>A media event: media save. Registered by default. Can be limited to content types.</summary>
    public const string MediaSave = "Umbraco.MediaSave";

    /// <summary>A media event: media emptied recycle bin. Can be limited to content types.</summary>
    public const string MediaEmptiedRecycleBin = "mediaEmptiedRecycleBin";

    /// <summary>A media event: media moved to recycle bin. Can be limited to content types.</summary>
    public const string MediaMovedToRecycleBin = "mediaMovedToRecycleBin";

    /// <summary>A media event: media moved. Can be limited to content types.</summary>
    public const string MediaMoved = "mediaMoved";

    /// <summary>An event of type other: document type changed.</summary>
    public const string DocumentTypeChanged = "documentTypeChanged";

    /// <summary>An event of type other: document type deleted.</summary>
    public const string DocumentTypeDeleted = "documentTypeDeleted";

    /// <summary>An event of type other: document type moved.</summary>
    public const string DocumentTypeMoved = "documentTypeMoved";

    /// <summary>An event of type other: document type saved.</summary>
    public const string DocumentTypeSaved = "documentTypeSaved";

    /// <summary>An event of type other: media type changed.</summary>
    public const string MediaTypeChanged = "mediaTypeChanged";

    /// <summary>An event of type other: media type deleted.</summary>
    public const string MediaTypeDeleted = "mediaTypeDeleted";

    /// <summary>An event of type other: media type moved.</summary>
    public const string MediaTypeMoved = "mediaTypeMoved";

    /// <summary>An event of type other: media type saved.</summary>
    public const string MediaTypeSaved = "mediaTypeSaved";

    /// <summary>An event of type other: member type changed.</summary>
    public const string MemberTypeChanged = "memberTypeChanged";

    /// <summary>An event of type other: member type deleted.</summary>
    public const string MemberTypeDeleted = "memberTypeDeleted";

    /// <summary>An event of type other: member type moved.</summary>
    public const string MemberTypeMoved = "memberTypeMoved";

    /// <summary>An event of type other: member type saved.</summary>
    public const string MemberTypeSaved = "memberTypeSaved";

    /// <summary>An event of type other: data type deleted.</summary>
    public const string DataTypeDeleted = "dataTypeDeleted";

    /// <summary>An event of type other: data type moved.</summary>
    public const string DataTypeMoved = "dataTypeMoved";

    /// <summary>An event of type other: data type saved.</summary>
    public const string DataTypeSaved = "dataTypeSaved";

    /// <summary>An event of type other: dictionary item deleted.</summary>
    public const string DictionaryItemDeleted = "dictionaryItemDeleted";

    /// <summary>An event of type other: dictionary item saved.</summary>
    public const string DictionaryItemSaved = "dictionaryItemSaved";

    /// <summary>An event of type other: domain deleted.</summary>
    public const string DomainDeleted = "domainDeleted";

    /// <summary>An event of type other: domain saved.</summary>
    public const string DomainSaved = "domainSaved";

    /// <summary>An event of type other: partial view deleted.</summary>
    public const string PartialViewDeleted = "partialViewDeleted";

    /// <summary>An event of type other: partial view saved.</summary>
    public const string PartialViewSaved = "partialViewSaved";

    /// <summary>An event of type other: script deleted.</summary>
    public const string ScriptDeleted = "scriptDeleted";

    /// <summary>An event of type other: script saved.</summary>
    public const string ScriptSaved = "scriptSaved";

    /// <summary>An event of type other: stylesheet deleted.</summary>
    public const string StylesheetDeleted = "stylesheetDeleted";

    /// <summary>An event of type other: stylesheet saved.</summary>
    public const string StylesheetSaved = "stylesheetSaved";

    /// <summary>An event of type other: template deleted.</summary>
    public const string TemplateDeleted = "templateDeleted";

    /// <summary>An event of type other: template saved.</summary>
    public const string TemplateSaved = "templateSaved";

    /// <summary>An event of type other: health check completed.</summary>
    public const string HealthCheckCompleted = "healthCheckCompleted";

    /// <summary>An event of type other: language deleted.</summary>
    public const string LanguageDeleted = "languageDeleted";

    /// <summary>An event of type other: language saved.</summary>
    public const string LanguageSaved = "languageSaved";

    /// <summary>An event of type other: assigned member roles.</summary>
    public const string AssignedMemberRoles = "assignedMemberRoles";

    /// <summary>An event of type other: exported member.</summary>
    public const string ExportedMember = "exportedMember";

    /// <summary>An event of type other: member deleted.</summary>
    public const string MemberDeleted = "memberDeleted";

    /// <summary>An event of type other: member group deleted.</summary>
    public const string MemberGroupDeleted = "memberGroupDeleted";

    /// <summary>An event of type other: member group saved.</summary>
    public const string MemberGroupSaved = "memberGroupSaved";

    /// <summary>An event of type other: member saved.</summary>
    public const string MemberSaved = "memberSaved";

    /// <summary>An event of type other: removed member roles.</summary>
    public const string RemovedMemberRoles = "removedMemberRoles";

    /// <summary>An event of type other: package imported.</summary>
    public const string PackageImported = "packageImported";

    /// <summary>An event of type other: public access entry deleted.</summary>
    public const string PublicAccessEntryDeleted = "publicAccessEntryDeleted";

    /// <summary>An event of type other: public access entry saved.</summary>
    public const string PublicAccessEntrySaved = "publicAccessEntrySaved";

    /// <summary>An event of type other: relation deleted.</summary>
    public const string RelationDeleted = "relationDeleted";

    /// <summary>An event of type other: relation saved.</summary>
    public const string RelationSaved = "relationSaved";

    /// <summary>An event of type other: relation type deleted.</summary>
    public const string RelationTypeDeleted = "relationTypeDeleted";

    /// <summary>An event of type other: relation type saved.</summary>
    public const string RelationTypeSaved = "relationTypeSaved";

    /// <summary>An event of type other: assigned user group permissions.</summary>
    public const string AssignedUserGroupPermissions = "assignedUserGroupPermissions";

    /// <summary>An event of type other: user deleted.</summary>
    public const string UserDeleted = "userDeleted";

    /// <summary>An event of type other: user forgot password requested.</summary>
    public const string UserForgotPasswordRequested = "userForgotPasswordRequested";

    /// <summary>An event of type other: user group deleted.</summary>
    public const string UserGroupDeleted = "UserGroupDeleted";

    /// <summary>An event of type other: user group saved.</summary>
    public const string UserGroupSaved = "userGroupSaved";

    /// <summary>An event of type other: user locked.</summary>
    public const string UserLocked = "userLocked";

    /// <summary>An event of type other: user login failed.</summary>
    public const string UserLoginFailed = "userLoginFailed";

    /// <summary>An event of type other: user login requires verification.</summary>
    public const string UserLoginRequiresVerification = "userLoginRequiresVerification";

    /// <summary>An event of type other: user login success.</summary>
    public const string UserLoginSuccess = "userLoginSuccess";

    /// <summary>An event of type other: user logout success.</summary>
    public const string UserLogoutSuccess = "userLogoutSuccess";

    /// <summary>An event of type other: user password changed.</summary>
    public const string UserPasswordChanged = "userPasswordChanged";

    /// <summary>An event of type other: user password reset.</summary>
    public const string UserPasswordReset = "userPasswordReset";

    /// <summary>An event of type other: user saved.</summary>
    public const string UserSaved = "userSaved";

    /// <summary>An event of type other: user two factor requested.</summary>
    public const string UserTwoFactorRequested = "userTwoFactorRequested";

    /// <summary>An event of type other: user unlocked.</summary>
    public const string UserUnlocked = "userUnlocked";
}
