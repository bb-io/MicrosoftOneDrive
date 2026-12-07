using Apps.MicrosoftOneDrive.Actions;
using Tests.MicrosoftOneDrive.Base;

namespace Tests.MicrosoftOneDrive;

[TestClass]
public class FolderActionTests : TestBase
{
    private FolderActions Actions => new(InvocationContext);

    [TestMethod]
    public async Task SearchFolders_ReturnsFolder()
    {
        // Arrange
        string folderName = "";

        // Act
        var result = await Actions.SearhFolders(folderName);

        // Assert
        PrintJsonResult(result);
        Assert.IsNotNull(result);
    }
}