using AustinS.TailwindCssTool.Binary;
using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using System.Net;
using System.Runtime.InteropServices;
using TUnit.Mocks.Http;

namespace AustinS.TailwindCssTool.Tests.Unit.Binary;

internal sealed class BinaryManagerTests : IDisposable
{
    private readonly MockFileSystem _fileSystem;
    private readonly MockHttpHandler _http;
    private readonly BinaryManager _sut;

    public BinaryManagerTests()
    {
        _fileSystem = new MockFileSystem();

        _http = Mock.HttpHandler();
        var httpClientFactory = IHttpClientFactory.Mock();

#pragma warning disable IDISP014 // BinaryManager disposes each client it gets, so the factory must return a new one per call.
        httpClientFactory.CreateClient(BinaryManager.HttpClientName).Returns(() => new HttpClient(_http, false));
#pragma warning restore IDISP014

        _sut = new BinaryManager(_fileSystem, httpClientFactory.Object, ILogger<BinaryManager>.Mock().Object);
    }

    public void Dispose()
    {
        _http.Dispose();
    }

    [Test]
    public async Task EnsureDownloadedAsync_VersionSpecified_BinaryAlreadyExists_ReturnsExistingPath(CancellationToken cancellationToken)
    {
        // Arrange
        const string versionArg = "v4.0.0";
        var expectedPath = Path.Combine(_sut.BinariesDirectory, $"{versionArg}_{_sut.BinaryFileName}");
        _fileSystem.AddEmptyFile(expectedPath);

        // Act
        var result = await _sut.EnsureDownloadedAsync(versionArg, cancellationToken);

        // Assert
        await Assert.That(result).IsEqualTo(expectedPath);
    }

    [Test]
    public async Task EnsureDownloadedAsync_VersionSpecified_BinaryDoesNotExist_DownloadsAndReturnsPath(CancellationToken cancellationToken)
    {
        // Arrange
        const string versionArg = "v4.0.0";
        const string downloadUrl = "http://localhost/download";
        var expectedPath = Path.Combine(_sut.BinariesDirectory, $"{versionArg}_{_sut.BinaryFileName}");

        On($"{_sut.GitHubApiBaseUrl}releases/tags/{versionArg}")
            .RespondWithJson($$"""
                  {
                      "tag_name": "{{versionArg}}",
                      "assets": [{ "name": "{{_sut.BinaryFileName}}", "browser_download_url": "{{downloadUrl}}" }]
                  }
                  """);

        On(downloadUrl).RespondWithString("fake-binary-content");

        // Act
        var result = await _sut.EnsureDownloadedAsync(versionArg, cancellationToken);

        // Assert
        await Assert.That(result).IsEqualTo(expectedPath);
        await Assert.That(_fileSystem.File.Exists(expectedPath)).IsTrue();
    }

    [Test]
    public async Task EnsureDownloadedAsync_NullVersion_LatestBinaryAlreadyDownloaded_ReturnsExistingPath(CancellationToken cancellationToken)
    {
        // Arrange
        const string latestVersion = "v4.0.0";
        var expectedPath = Path.Combine(_sut.BinariesDirectory, $"{latestVersion}_{_sut.BinaryFileName}");

        On($"{_sut.GitHubApiBaseUrl}releases/latest")
            .RespondWithJson($$"""
                  {
                      "tag_name": "{{latestVersion}}",
                      "assets": [{ "name": "{{_sut.BinaryFileName}}", "browser_download_url": "http://localhost/download" }]
                  }
                  """);

        _fileSystem.AddEmptyFile(expectedPath);

        // Act
        var result = await _sut.EnsureDownloadedAsync(null, cancellationToken);

        // Assert
        await Assert.That(result).IsEqualTo(expectedPath);
    }

    [Test]
    public async Task EnsureDownloadedAsync_NullVersion_DownloadsLatestAndReturnsPath(CancellationToken cancellationToken)
    {
        // Arrange
        const string latestVersion = "v4.0.0";
        const string downloadUrl = "http://localhost/download";
        var expectedPath = Path.Combine(_sut.BinariesDirectory, $"{latestVersion}_{_sut.BinaryFileName}");

        On($"{_sut.GitHubApiBaseUrl}releases/latest")
            .RespondWithJson($$"""
                  {
                      "tag_name": "{{latestVersion}}",
                      "assets": [{ "name": "{{_sut.BinaryFileName}}", "browser_download_url": "{{downloadUrl}}" }]
                  }
                  """);

        On(downloadUrl).RespondWithString("fake-binary-content");

        // Act
        var result = await _sut.EnsureDownloadedAsync(null, cancellationToken);

        // Assert
        await Assert.That(result).IsEqualTo(expectedPath);
        await Assert.That(_fileSystem.File.Exists(expectedPath)).IsTrue();
    }

    [Test]
    public async Task EnsureDownloadedAsync_InvalidVersionFormat_Throws(CancellationToken cancellationToken)
    {
        // Act & Assert
        await Assert.That(async () => await _sut.EnsureDownloadedAsync("not-a-valid-semver", cancellationToken)).Throws<Exception>();
    }

    [Test]
    public async Task EnsureDownloadedAsync_GitHubApiReturnsNotFound_ThrowsHttpRequestException(CancellationToken cancellationToken)
    {
        // Arrange
        On($"{_sut.GitHubApiBaseUrl}releases/latest").Respond(HttpStatusCode.NotFound);

        // Act & Assert
        var exception = await Assert.That(async () => await _sut.EnsureDownloadedAsync(null, cancellationToken))
            .Throws<HttpRequestException>();
        await Assert.That(exception?.StatusCode).IsEqualTo(HttpStatusCode.NotFound);
    }

    [Test]
    [Arguments(null, "latest")]
    [Arguments("v5.0.0", "tags/v5.0.0")]
    public async Task EnsureDownloadedAsync_GitHubApiNonFatalError_InstalledBinaryExists_UsesLatestInstalled(
        string? versionArg,
        string releaseEndpoint,
        CancellationToken cancellationToken)
    {
        // Arrange - v4.0.0 and v3.4.17 are installed; requested version does not exist.
        var latestInstalledPath = Path.Combine(_sut.BinariesDirectory, $"v4.0.0_{_sut.BinaryFileName}");
        _fileSystem.AddEmptyFile(latestInstalledPath);
        _fileSystem.AddEmptyFile(Path.Combine(_sut.BinariesDirectory, $"v3.4.17_{_sut.BinaryFileName}"));

        On($"{_sut.GitHubApiBaseUrl}releases/{releaseEndpoint}").Respond(HttpStatusCode.ServiceUnavailable);

        // Act
        var result = await _sut.EnsureDownloadedAsync(versionArg, cancellationToken);

        // Assert
        await Assert.That(result).IsEqualTo(latestInstalledPath);
    }

    [Test]
    public async Task EnsureDownloadedAsync_GitHubApiNonFatalError_NoInstalledBinary_Rethrows(CancellationToken cancellationToken)
    {
        // Arrange
        On($"{_sut.GitHubApiBaseUrl}releases/latest").Respond(HttpStatusCode.ServiceUnavailable);

        // Act & Assert
        var exception = await Assert.That(async () => await _sut.EnsureDownloadedAsync(null, cancellationToken))
            .Throws<HttpRequestException>();
        await Assert.That(exception?.StatusCode).IsEqualTo(HttpStatusCode.ServiceUnavailable);
    }

    [Test]
    [Arguments(HttpStatusCode.Forbidden)]
    [Arguments(HttpStatusCode.TooManyRequests)]
    public async Task EnsureDownloadedAsync_RateLimited_VersionSpecified_FallsBackToDirectUrl(
        HttpStatusCode rateLimitStatusCode,
        CancellationToken cancellationToken)
    {
        // Arrange
        const string versionArg = "v4.0.0";
        var downloadUrl = new Uri(_sut.GitHubBaseUrl, $"releases/download/{versionArg}/{_sut.BinaryFileName}");
        var expectedPath = Path.Combine(_sut.BinariesDirectory, $"{versionArg}_{_sut.BinaryFileName}");

        // GitHub API is rate-limited.
        On($"{_sut.GitHubApiBaseUrl}releases/tags/{versionArg}").Respond(rateLimitStatusCode);

        // Direct version check and download fall back to github.com URLs.
        On(new Uri(_sut.GitHubBaseUrl, $"releases/tag/{versionArg}").ToString()).Respond(HttpStatusCode.OK);
        On(downloadUrl.ToString()).RespondWithString("fake-binary-content");

        // Act
        var result = await _sut.EnsureDownloadedAsync(versionArg, cancellationToken);

        // Assert
        await Assert.That(result).IsEqualTo(expectedPath);
        await Assert.That(_fileSystem.File.Exists(expectedPath)).IsTrue();
    }

    [Test]
    public async Task EnsureDownloadedAsync_RateLimited_VersionSpecified_DirectUrlNotFound_Throws(CancellationToken cancellationToken)
    {
        // Arrange
        const string versionArg = "v4.0.0";

        On($"{_sut.GitHubApiBaseUrl}releases/tags/{versionArg}").Respond(HttpStatusCode.Forbidden);

        // The direct version-existence check returns 404 -> version simply does not exist.
        On(new Uri(_sut.GitHubBaseUrl, $"releases/tag/{versionArg}").ToString())
            .Respond(HttpStatusCode.NotFound);

        // Act & Assert
        var exception = await Assert.That(async () => await _sut.EnsureDownloadedAsync(versionArg, cancellationToken))
            .Throws<HttpRequestException>();
        await Assert.That(exception?.StatusCode).IsEqualTo(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task CleanDownloads_Succeeds_DeletesAllBinaries()
    {
        // Arrange
        var fileSystem = IFileSystem.Mock();
        var directory = IDirectory.Mock();
        var file = IFile.Mock();
        fileSystem.Directory.Returns(directory);
        fileSystem.File.Returns(file);
        var binaryPath1 = Path.Combine(_sut.BinariesDirectory, $"v4.0.0_{_sut.BinaryFileName}");
        var binaryPath2 = Path.Combine(_sut.BinariesDirectory, $"v3.4.0_{_sut.BinaryFileName}");

        directory.Exists(_sut.BinariesDirectory).Returns(true);
        directory
            .EnumerateFiles(_sut.BinariesDirectory, "v*_tailwindcss*", SearchOption.TopDirectoryOnly)
            .Returns([binaryPath1, binaryPath2]);

        var deletedPaths = new List<string>();
        file.Delete(Any<string>()).Callback((string path) => deletedPaths.Add(path));

        var sut = new BinaryManager(
            fileSystem.Object,
            IHttpClientFactory.Mock().Object,
            ILogger<BinaryManager>.Mock().Object);

        // Act
        sut.CleanDownloads();

        // Assert
        await Assert.That(deletedPaths).IsEquivalentTo([binaryPath2, binaryPath1], CollectionOrdering.Matching);
    }

    [Test]
    public async Task CleanDownloads_DeletionFails_ContinuesAndDoesNotThrow()
    {
        // Arrange
        var fileSystem = IFileSystem.Mock();
        var directory = IDirectory.Mock();
        var file = IFile.Mock();
        fileSystem.Directory.Returns(directory);
        fileSystem.File.Returns(file);
        var binaryPath = Path.Combine(_sut.BinariesDirectory, $"v4.0.0_{_sut.BinaryFileName}");

        directory.Exists(_sut.BinariesDirectory).Returns(true);

        directory
            .EnumerateFiles(_sut.BinariesDirectory, "v*_tailwindcss*", SearchOption.TopDirectoryOnly)
            .Returns([binaryPath]);

        file.Delete(binaryPath).Throws(new IOException("Access denied."));

        var sut = new BinaryManager(
            fileSystem.Object,
            IHttpClientFactory.Mock().Object,
            ILogger<BinaryManager>.Mock().Object);

        // Act & Assert
        await Assert.That(() => sut.CleanDownloads()).ThrowsNothing();
    }

    [Test]
    [RunOn(TUnit.Core.Enums.OS.Linux)]
    public async Task Constructor_BinaryFileName_LinuxX64_WithMuslLibrary_HasMuslSuffix()
    {
        // Arrange
        Skip.Unless(RuntimeInformation.OSArchitecture is Architecture.X64, "Can only be run on X64");
        _fileSystem.AddEmptyFile("/lib/ld-musl-x86_64.so.1");

        // Act
        var sut = new BinaryManager(
            _fileSystem,
            IHttpClientFactory.Mock().Object,
            ILogger<BinaryManager>.Mock().Object);

        // Assert
        await Assert.That(sut.BinaryFileName).IsEqualTo("tailwindcss-linux-x64-musl");
    }

    private RequestSetup On(string url)
    {
        return _http.OnRequest(r => r.Matching(m => m.RequestUri?.AbsoluteUri == url));
    }
}
