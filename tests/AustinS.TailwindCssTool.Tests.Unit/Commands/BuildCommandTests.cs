using AustinS.TailwindCssTool.Binary;
using AustinS.TailwindCssTool.Commands;

namespace AustinS.TailwindCssTool.Tests.Unit.Commands;

internal sealed class BuildCommandTests
{
    private readonly IBinaryManagerMock _binaryManager;
    private readonly IBinaryProcessFactoryMock _binaryProcessFactory;
    private readonly BuildCommand _sut;

    public BuildCommandTests()
    {
        _binaryManager = IBinaryManager.Mock();
        _binaryProcessFactory = IBinaryProcessFactory.Mock();

        _sut = new BuildCommand(_binaryManager, _binaryProcessFactory);
    }

    [Test]
    [Arguments(false, null)]
    [Arguments(false, "v4.0.0")]
    [Arguments(true, null)]
    [Arguments(true, "v3.4.17")]
    public async Task HandleAsync_Success(bool minify, string? tailwindVersion, CancellationToken cancellationToken)
    {
        // Arrange
        const string input = "input.css";
        const string output = "output.css";
        const string binaryFilePath = "/path/to/binary";

        _binaryManager
            .EnsureDownloadedAsync(tailwindVersion, cancellationToken)
            .Returns(binaryFilePath);

        using var process = IBinaryProcess.Mock();
        _binaryProcessFactory.Create(binaryFilePath, input, output, minify, false).Returns(process);

        // Act
        await _sut.HandleAsync(input, output, cancellationToken, minify, tailwindVersion);

        // Assert
        _binaryManager.EnsureDownloadedAsync(tailwindVersion, cancellationToken).WasCalled(Times.Once);
        _binaryProcessFactory.Create(binaryFilePath, input, output, minify, false).WasCalled(Times.Once);
        process.Start().WasCalled(Times.Once);
        process.WaitForExitAsync(cancellationToken).WasCalled(Times.Once);
    }
}
