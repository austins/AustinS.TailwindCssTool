namespace AustinS.TailwindCssTool.Binary;

/// <summary>
/// Manages the binary for the Tailwind CSS standalone CLI.
/// </summary>
internal interface IBinaryManager
{
    /// <summary>
    /// The path to the binaries directory that resides next to the app.
    /// </summary>
    public string BinariesDirectory { get; }

    /// <summary>
    /// The binary file name.
    /// </summary>
    public string BinaryFileName { get; }

    /// <summary>
    /// The base URL for the GitHub API. Must end with a trailing slash.
    /// </summary>
    public Uri GitHubApiBaseUrl { get; }

    /// <summary>
    /// The base URL for the repo on GitHub. Must end with a trailing slash.
    /// </summary>
    public Uri GitHubBaseUrl { get; }

    /// <summary>
    /// Ensures that the requested Tailwind CSS standalone CLI binary is downloaded.
    /// </summary>
    /// <param name="versionArg">Optional version to download. Latest if not specified.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Path to the binary.</returns>
    public Task<string> EnsureDownloadedAsync(string? versionArg, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes all downloaded Tailwind CSS binaries.
    /// </summary>
    public void CleanDownloads();
}
