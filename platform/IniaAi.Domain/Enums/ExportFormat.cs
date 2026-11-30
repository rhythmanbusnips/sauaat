// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace IniaAi.Domain.Enums;

/// <summary>
/// The formats a workflow execution's report can be asked for. A build exports only the formats it
/// registers a report writer for, and refuses the others.
/// </summary>
public enum ExportFormat
{
    /// <summary>
    /// Microsoft Word document format (.docx).
    /// </summary>
    Word,

    /// <summary>
    /// Portable Document Format (.pdf). No build registers a report writer for it, so an export in it is refused.
    /// </summary>
    Pdf,

    /// <summary>
    /// Markdown document format (.md).
    /// </summary>
    Markdown
}