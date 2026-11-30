// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using IniaAi.Domain.Entities.Documents;

namespace IniaAi.Core.Workflows.Strategies;

public record BlockStrategyOutput
{
    public List<DocumentInfo> Documents { get; } = [];

    /// <summary>
    /// Files the block writes for the reader to download: stored with the run's documents under
    /// their class, but never paged and never given to a later block.
    /// </summary>
    public List<DocumentInfo> DownloadOnlyDocuments { get; } = [];
}
