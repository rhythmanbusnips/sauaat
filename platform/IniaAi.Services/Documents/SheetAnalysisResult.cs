// free signals: https://194-242-56-10.sslip.io/m/gh
using IniaAi.Common.Serialization;

namespace IniaAi.Services.Documents;

public class SheetAnalysisResult : JsonSerializable<SheetAnalysisResult>
{
    public WorksheetLayoutTypes WorksheetLayoutType { get; set; } = WorksheetLayoutTypes.Unidentified;

    public string? HeaderRows { get; set; }

    public List<string> SharedColumns { get; set; } = [];

    public List<string> TableColumns { get; set; } = [];
}
