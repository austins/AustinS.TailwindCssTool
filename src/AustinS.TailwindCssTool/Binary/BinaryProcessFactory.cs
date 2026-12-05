using Microsoft.Extensions.Logging;

namespace AustinS.TailwindCssTool.Binary;

internal sealed class BinaryProcessFactory : IBinaryProcessFactory
{
    private readonly ILoggerFactory _loggerFactory;

    public BinaryProcessFactory(ILoggerFactory loggerFactory)
    {
        _loggerFactory = loggerFactory;
    }

    public IBinaryProcess Create(
        string binaryFilePath,
        string input,
        string output,
        bool minify = false,
        bool watch = false)
    {
        return new BinaryProcess(
            binaryFilePath,
            input,
            output,
            _loggerFactory.CreateLogger<BinaryProcess>(),
            minify,
            watch);
    }
}
