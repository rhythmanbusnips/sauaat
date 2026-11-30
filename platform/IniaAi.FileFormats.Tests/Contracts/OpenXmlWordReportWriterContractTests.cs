// free signals: https://194-242-56-10.sslip.io/m/gh
using IniaAi.FileFormats.ContractTests.Word;
using IniaAi.FileFormats.Word;
using IniaAi.FileFormats.Word.OpenXml;
using Microsoft.Extensions.Logging.Abstractions;

namespace IniaAi.FileFormats.Tests.Contracts;

public class OpenXmlWordReportWriterContractTests : WordReportWriterContract
{
    protected override IReportFileWriter Writer { get; } = new OpenXmlWordReportWriter(NullLogger<OpenXmlWordReportWriter>.Instance);
}
