namespace AustinS.TailwindCssTool.Binary;

/// <summary>
/// A process of the Tailwind CSS standalone CLI binary.
/// </summary>
internal interface IBinaryProcess : IDisposable
{
    /// <summary>
    /// Start the process.
    /// </summary>
    public void Start();

    /// <summary>
    /// Wait for the process to exit gracefully or a cancellation is requested, then dispose of the process.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    public Task WaitForExitAsync(CancellationToken cancellationToken);
}
