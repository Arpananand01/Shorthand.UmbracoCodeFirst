using Shorthand.UmbracoCodeFirst.Backoffice.Synchronization;
using Shorthand.UmbracoCodeFirst.Metadata;
using Shorthand.UmbracoCodeFirst.Synchronization;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.PropertyEditors;
using Umbraco.Cms.Core.Serialization;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Services.OperationStatus;

namespace Shorthand.UmbracoCodeFirst.Umbraco.Tests;

public class UmbracoCodeFirstDefinitionStoreConfigurationTests {
    [Theory]
    [InlineData(true, SynchronizationStatus.Unchanged)]
    [InlineData(false, SynchronizationStatus.Updated)]
    public async Task ApplyAsync_SuffixedDataTypeName_DependsOnExistingCollision_Async(
        bool hasCollision,
        SynchronizationStatus expectedStatus) {
        // Arrange
        var dataType = A.Fake<IDataType>();
        dataType.Name = "Picker (1)";
        dataType.ParentId = -1;
        dataType.ConfigurationData = new Dictionary<string, object> { ["shorthand.umbraco-codefirst"] = "picker" };
        A.CallTo(() => dataType.Key).Returns(Guid.NewGuid());
        A.CallTo(() => dataType.EditorAlias).Returns("Umbraco.MediaPicker3");
        dataType.EditorUiAlias = "Umb.PropertyEditorUi.MediaPicker";
        var other = A.Fake<IDataType>();
        A.CallTo(() => other.Key).Returns(Guid.NewGuid());
        A.CallTo(() => other.Name).Returns(hasCollision ? "Picker" : "Other");
        other.ConfigurationData = new Dictionary<string, object>();
        var dataTypeService = A.Fake<IDataTypeService>();
        A.CallTo(() => dataTypeService.GetAllAsync())
            .Returns(Task.FromResult<IEnumerable<IDataType>>([dataType, other]));
        A.CallTo(() => dataTypeService.UpdateAsync(dataType, A<Guid>._))
            .Returns(Attempt.SucceedWithStatus(DataTypeOperationStatus.Success, dataType));
        var store = new UmbracoCodeFirstDefinitionStore(
            dataTypeService, null!, null!, null!, null!, null!, null!, null!, null!,
            null!, null!, null!, null!, null!, null!, null!, NullLogger<UmbracoCodeFirstDefinitionStore>.Instance);
        var definition = new CodeFirstDefinition(
            CodeFirstDefinitionKind.DataType, "picker", "Picker", "Umbraco.MediaPicker3", [],
            EditorUiAlias: "Umb.PropertyEditorUi.MediaPicker");

        // Act
        var status = await store.ApplyAsync(definition, CancellationToken.None);

        // Assert
        status.Status.ShouldBe(expectedStatus);
        dataType.Name.ShouldBe(hasCollision ? "Picker (1)" : "Picker");
        A.CallTo(() => dataTypeService.UpdateAsync(dataType, A<Guid>._))
            .MustHaveHappened(hasCollision ? 0 : 1, Times.Exactly);
    }

    [Fact]
    public async Task ApplyAsync_ManualDataTypeWithSameName_SkipsWithoutCreating_Async() {
        // Arrange
        var manual = A.Fake<IDataType>();
        A.CallTo(() => manual.Key).Returns(Guid.NewGuid());
        A.CallTo(() => manual.Name).Returns("picker");
        A.CallTo(() => manual.ConfigurationData).Returns(new Dictionary<string, object>());
        var dataTypeService = A.Fake<IDataTypeService>();
        A.CallTo(() => dataTypeService.GetAllAsync())
            .Returns(Task.FromResult<IEnumerable<IDataType>>([manual]));
        var store = CreateStore(dataTypeService, CreatePropertyEditors("Umbraco.MediaPicker3"));
        var definition = new CodeFirstDefinition(
            CodeFirstDefinitionKind.DataType, "picker", "Picker", "Umbraco.MediaPicker3", [],
            EditorUiAlias: "Umb.PropertyEditorUi.MediaPicker");

        // Act
        var result = await store.ApplyAsync(definition, CancellationToken.None);

        // Assert
        result.Status.ShouldBe(SynchronizationStatus.Skipped);
        result.Message.ShouldBe(
            "A Data Type named 'Picker' that is not owned by Code First already exists. "
            + "Rename the declaration or delete the manual Data Type.");
        A.CallTo(() => dataTypeService.CreateAsync(A<IDataType>._, A<Guid>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task ApplyAsync_BuiltInDataTypeWithSameName_CreatesDataType_Async() {
        // Arrange
        var builtIn = A.Fake<IDataType>();
        A.CallTo(() => builtIn.Key).Returns(Constants.DataTypes.Guids.TextareaGuid);
        A.CallTo(() => builtIn.Name).Returns("Textarea");
        A.CallTo(() => builtIn.ConfigurationData).Returns(new Dictionary<string, object>());
        var dataTypeService = A.Fake<IDataTypeService>();
        A.CallTo(() => dataTypeService.GetAllAsync())
            .Returns(Task.FromResult<IEnumerable<IDataType>>([builtIn]));
        A.CallTo(() => dataTypeService.CreateAsync(A<IDataType>._, A<Guid>._))
            .ReturnsLazily((IDataType dataType, Guid _) =>
                Attempt.SucceedWithStatus(DataTypeOperationStatus.Success, dataType));
        var store = CreateStore(dataTypeService, CreatePropertyEditors("Umbraco.TextArea"));
        var definition = new CodeFirstDefinition(
            CodeFirstDefinitionKind.DataType, "summary", "Textarea", "Umbraco.TextArea", [],
            EditorUiAlias: "Umb.PropertyEditorUi.TextArea");

        // Act
        var result = await store.ApplyAsync(definition, CancellationToken.None);

        // Assert
        result.Status.ShouldBe(SynchronizationStatus.Created);
        A.CallTo(() => dataTypeService.CreateAsync(
                A<IDataType>.That.Matches(dataType => dataType.Name == "Textarea"), A<Guid>._))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task ApplyAsync_OwnedSuffixedDataTypeNextToManualOne_Updates_Async() {
        // Arrange
        var owned = A.Fake<IDataType>();
        owned.Name = "Picker (1)";
        owned.ParentId = -1;
        owned.ConfigurationData = new Dictionary<string, object> { ["shorthand.umbraco-codefirst"] = "picker" };
        A.CallTo(() => owned.Key).Returns(Guid.NewGuid());
        A.CallTo(() => owned.EditorAlias).Returns("Umbraco.MediaPicker3");
        owned.EditorUiAlias = "Umb.PropertyEditorUi.MediaPicker";
        var manual = A.Fake<IDataType>();
        A.CallTo(() => manual.Key).Returns(Guid.NewGuid());
        A.CallTo(() => manual.Name).Returns("Picker");
        A.CallTo(() => manual.ConfigurationData).Returns(new Dictionary<string, object>());
        var dataTypeService = A.Fake<IDataTypeService>();
        A.CallTo(() => dataTypeService.GetAllAsync())
            .Returns(Task.FromResult<IEnumerable<IDataType>>([manual, owned]));
        A.CallTo(() => dataTypeService.UpdateAsync(owned, A<Guid>._))
            .Returns(Attempt.SucceedWithStatus(DataTypeOperationStatus.Success, owned));
        var store = CreateStore(dataTypeService, CreatePropertyEditors("Umbraco.MediaPicker3"));
        var definition = new CodeFirstDefinition(
            CodeFirstDefinitionKind.DataType, "picker", "Picker", "Umbraco.MediaPicker3", [],
            ConfigurationJson: """{"multiple":true}""",
            EditorUiAlias: "Umb.PropertyEditorUi.MediaPicker");

        // Act
        var result = await store.ApplyAsync(definition, CancellationToken.None);

        // Assert
        result.Status.ShouldBe(SynchronizationStatus.Updated);
        owned.Name.ShouldBe("Picker (1)");
        A.CallTo(() => dataTypeService.UpdateAsync(owned, A<Guid>._)).MustHaveHappenedOnceExactly();
        A.CallTo(() => dataTypeService.CreateAsync(A<IDataType>._, A<Guid>._)).MustNotHaveHappened();
    }

    [Fact]
    public void Keys_BuiltInDataTypes_ContainsEveryInstallerDataType() {
        // Act
        var keys = UmbracoBuiltInDataTypes.Keys;

        // Assert
        keys.Count.ShouldBe(37);
        keys.ShouldContain(Constants.DataTypes.Guids.TextstringGuid);
        keys.ShouldContain(Guid.Parse(Constants.DataTypes.Guids.LabelPixels));
    }

    [Theory]
    [InlineData("""{"items":["csharp","javascript"],"nested":{"enabled":true,"count":3}}""")]
    [InlineData("{}")]
    public async Task ApplyAsync_UnchangedConfiguration_DoesNotUpdate_Async(string json) {
        // Arrange
        var dataType = A.Fake<IDataType>();
        var configuration = new Dictionary<string, object> {
            ["shorthand.umbraco-codefirst"] = "codingLanguage",
            ["items"] = new[] { "csharp", "javascript" },
            ["nested"] = new Dictionary<string, object> { ["count"] = 3, ["enabled"] = true },
            ["manualSetting"] = "preserved",
        };
        A.CallTo(() => dataType.ConfigurationData).Returns(configuration);
        A.CallTo(() => dataType.Name).Returns("Coding language");
        A.CallTo(() => dataType.ParentId).Returns(-1);
        A.CallTo(() => dataType.EditorAlias).Returns("Umbraco.DropDown.Flexible");
        A.CallTo(() => dataType.EditorUiAlias).Returns("Umb.PropertyEditorUi.Dropdown");
        var dataTypeService = A.Fake<IDataTypeService>();
        A.CallTo(() => dataTypeService.GetAllAsync())
            .Returns(Task.FromResult<IEnumerable<IDataType>>([dataType]));
        var store = new UmbracoCodeFirstDefinitionStore(
            dataTypeService, null!, null!, null!, null!, null!, null!, null!, null!,
            null!, null!, null!, null!, null!, null!, null!, NullLogger<UmbracoCodeFirstDefinitionStore>.Instance);
        var definition = new CodeFirstDefinition(
            CodeFirstDefinitionKind.DataType, "codingLanguage", "Coding language", "Umbraco.DropDown.Flexible", [],
            ConfigurationJson: json, EditorUiAlias: "Umb.PropertyEditorUi.Dropdown");

        // Act
        var status = await store.ApplyAsync(definition, CancellationToken.None);

        // Assert
        status.Status.ShouldBe(SynchronizationStatus.Unchanged);
        configuration["manualSetting"].ShouldBe("preserved");
        A.CallTo(() => dataTypeService.UpdateAsync(A<IDataType>._, A<Guid>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task ApplyAsync_FailedBlockUpdate_RestoresInMemoryConfiguration_Async() {
        // Arrange
        var dataType = A.Fake<IDataType>();
        dataType.Name = "Existing";
        dataType.ParentId = -1;
        dataType.EditorUiAlias = "Umb.PropertyEditorUi.BlockList";
        A.CallTo(() => dataType.EditorAlias).Returns("Umbraco.BlockList");
        dataType.ConfigurationData = new Dictionary<string, object> {
            ["shorthand.umbraco-codefirst"] = "blocks",
            ["blocks"] = new[] { "previous" },
            ["manualSetting"] = "preserved",
        };
        var dataTypeService = A.Fake<IDataTypeService>();
        A.CallTo(() => dataTypeService.GetAllAsync())
            .Returns(Task.FromResult<IEnumerable<IDataType>>([dataType]));
        A.CallTo(() => dataTypeService.UpdateAsync(dataType, A<Guid>._))
            .Throws(new InvalidOperationException("Update failed."));
        var store = new UmbracoCodeFirstDefinitionStore(
            dataTypeService, null!, null!, null!, null!, null!, null!, null!, null!,
            null!, null!, null!, null!, null!, null!, null!, NullLogger<UmbracoCodeFirstDefinitionStore>.Instance);
        var definition = new CodeFirstDefinition(
            CodeFirstDefinitionKind.DataType, "blocks", "Changed", "Umbraco.BlockList", [],
            EditorUiAlias: "Umb.PropertyEditorUi.BlockList",
            EditorConfiguration: new CodeFirstEditorConfiguration("Umbraco.BlockList", "{}") { BlockTypes = [] });

        // Act & Assert
        await Should.ThrowAsync<InvalidOperationException>(() => store.ApplyAsync(definition, CancellationToken.None));

        dataType.Name.ShouldBe("Existing");
        dataType.ConfigurationData["blocks"].ShouldBeOfType<string[]>().ShouldBe(["previous"]);
        dataType.ConfigurationData["manualSetting"].ShouldBe("preserved");
    }

    [Theory]
    [InlineData("""{"items":["csharp","javascript"],"other":[1,"two"],"nested":{"items":["a","b"]}}""")]
    [InlineData("""{"items":[]}""")]
    public async Task ApplyAsync_DropdownItems_AreValidStringLists_Async(string json) {
        // Arrange
        var dataType = A.Fake<IDataType>();
        var configuration = new Dictionary<string, object> {
            ["shorthand.umbraco-codefirst"] = "codingLanguage",
        };
        A.CallTo(() => dataType.ConfigurationData).Returns(configuration);
        A.CallTo(() => dataType.Name).Returns("Coding language");
        A.CallTo(() => dataType.ParentId).Returns(-1);
        A.CallTo(() => dataType.EditorAlias).Returns("Umbraco.DropDown.Flexible");
        A.CallTo(() => dataType.EditorUiAlias).Returns("Umb.PropertyEditorUi.Dropdown");
        var dataTypeService = A.Fake<IDataTypeService>();
        A.CallTo(() => dataTypeService.GetAllAsync())
            .Returns(Task.FromResult<IEnumerable<IDataType>>([dataType]));
        A.CallTo(() => dataTypeService.UpdateAsync(dataType, A<Guid>._))
            .Returns(Attempt.SucceedWithStatus(DataTypeOperationStatus.Success, dataType));
        var store = new UmbracoCodeFirstDefinitionStore(
            dataTypeService, null!, null!, null!, null!, null!, null!, null!, null!,
            null!, null!, null!, null!, null!, null!, null!, NullLogger<UmbracoCodeFirstDefinitionStore>.Instance);
        var definition = new CodeFirstDefinition(
            CodeFirstDefinitionKind.DataType,
            "codingLanguage",
            "Coding language",
            "Umbraco.DropDown.Flexible",
            [],
            ConfigurationJson: json,
            EditorUiAlias: "Umb.PropertyEditorUi.Dropdown");

        // Act
        var status = await store.ApplyAsync(definition, CancellationToken.None);
        var repeated = await store.ApplyAsync(definition, CancellationToken.None);

        // Assert
        status.Status.ShouldBe(SynchronizationStatus.Updated);
        repeated.Status.ShouldBe(SynchronizationStatus.Unchanged);
        A.CallTo(() => dataTypeService.UpdateAsync(dataType, A<Guid>._)).MustHaveHappenedOnceExactly();
        var items = configuration["items"].ShouldBeAssignableTo<IEnumerable<string>>();
        var validator = new ValueListUniqueValueValidator(A.Fake<IConfigurationEditorJsonSerializer>());
        validator.Validate(items, null, null, null!).ShouldBeEmpty();
        if(configuration.TryGetValue("other", out var other)) {
            other.ShouldBeOfType<object[]>().ShouldBe([1, "two"]);
            var nested = configuration["nested"].ShouldBeOfType<Dictionary<string, object>>();
            nested["items"].ShouldBeAssignableTo<IEnumerable<string>>().ShouldBe(["a", "b"]);
        }
    }

    private static UmbracoCodeFirstDefinitionStore CreateStore(
            IDataTypeService dataTypeService,
            PropertyEditorCollection propertyEditors) =>
        new(
            dataTypeService, null!, null!, null!, null!, null!, null!, null!, null!,
            propertyEditors, A.Fake<IConfigurationEditorJsonSerializer>(), null!, null!, null!, null!, null!,
            NullLogger<UmbracoCodeFirstDefinitionStore>.Instance);

    private static PropertyEditorCollection CreatePropertyEditors(string editorAlias) {
        var editor = A.Fake<IDataEditor>();
        A.CallTo(() => editor.Alias).Returns(editorAlias);
        return new PropertyEditorCollection(new DataEditorCollection(() => [editor]));
    }
}
