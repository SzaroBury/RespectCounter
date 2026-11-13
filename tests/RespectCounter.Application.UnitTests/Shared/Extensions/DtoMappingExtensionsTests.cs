namespace RespectCounter.Application.UnitTests.Shared.Extensions;

public class DtoMappingExtensionsTests
{
    public DtoMappingExtensionsTests()
    {
        
    }

    private void Handle_ShouldReturnActivityDTO_OnSuccessfulUpdate() { }
    private void Handle_ShouldCallUpdateTagsAsyncAndSaveActivityAsync() { }
    private void Handle_ShouldReturnDTOWithCorrectUserId() { }

    private void Handle_ShouldCallToGuidExtension_ForUserId() { }
    private void Handle_ShouldThrowInvalidOperationException_WhenUserNotFound() { }
    private void Handle_ShouldThrowInvalidOperationException_WhenActivityNotFound() { }
    private void Handle_ShouldCallFindByIdAsync_ForUserAndActivity() { }

    private void UpdateTagsAsync_ShouldAddExistingTags_WithoutCreatingNewOnes() { }
    private void UpdateTagsAsync_ShouldCreateNewTag_WhenTagDoesNotExist() { }
    private void UpdateTagsAsync_ShouldAddActivityTagToActivityTagsCollection() { }
    private void UpdateTagsAsync_ShouldHandleTagsSeparatedByComma() { }
    private void UpdateTagsAsync_ShouldHandleCaseInsensitiveTagMatching() { }

    private void SaveActivityAsync_ShouldCallWriteRepositoryUpdate() { }
    private void SaveActivityAsync_ShouldCallUnitOfWorkCommitAsync() { }
}