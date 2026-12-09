using AustinS.TailwindCssTool.Binary;
using AustinS.TailwindCssTool.Commands;

namespace AustinS.TailwindCssTool.Tests.Unit.Commands;

internal sealed class CleanCommandTests
{
    private readonly IBinaryManagerMock _binaryManager;
    private readonly CleanCommand _sut;

    public CleanCommandTests()
    {
        _binaryManager = IBinaryManager.Mock();

        _sut = new CleanCommand(_binaryManager);
    }

    [Test]
    public void Handle_Success()
    {
        // Act
        _sut.Handle();

        // Assert
        _binaryManager.CleanDownloads().WasCalled(Times.Once);
    }
}
