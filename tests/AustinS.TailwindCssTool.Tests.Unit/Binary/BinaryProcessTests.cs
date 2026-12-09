using AustinS.TailwindCssTool.Binary;

namespace AustinS.TailwindCssTool.Tests.Unit.Binary;

internal sealed class BinaryProcessTests : IDisposable
{
    private readonly BinaryProcess _sut = new(
        "/path/to/binary",
        "input.css",
        "output.css",
        ILogger<BinaryProcess>.Mock().Object);

    public void Dispose()
    {
        _sut.Dispose();
    }

    [Test]
    public async Task WaitForExitAsync_NotStarted_Returns(CancellationToken cancellationToken)
    {
        // Act & Assert
        await Assert.That(async () => await _sut.WaitForExitAsync(cancellationToken)).ThrowsNothing();
    }

    [Test]
    public async Task Dispose_NotStarted_Returns()
    {
        // Act & Assert
        await Assert.That(() => _sut.Dispose()).ThrowsNothing();
    }
}
