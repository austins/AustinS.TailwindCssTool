using AustinS.TailwindCssTool.Binary;

namespace AustinS.TailwindCssTool.Tests.Unit.Binary;

internal sealed class BinaryProcessFactoryTests
{
    private readonly BinaryProcessFactory _sut = new(ILoggerFactory.Mock().Object);

    [Test]
    [Arguments(false, false)]
    [Arguments(false, true)]
    [Arguments(true, false)]
    [Arguments(true, true)]
    public async Task Create_Success(bool minify, bool watch)
    {
        // Arrange
        const string binaryFilePath = "/path/to/binary";
        const string input = "input.css";
        const string output = "output.css";

        // Act
        using var process = _sut.Create(binaryFilePath, input, output, minify, watch);

        // Assert
        await Assert.That(process).IsTypeOf<BinaryProcess>();
    }
}
