// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using IniaAi.FileFormats.ContractTests.Unlock;
using IniaAi.FileFormats.Unlock;

namespace IniaAi.FileFormats.Tests.Contracts;

public class OpenDocumentUnlockerContractTests : DocumentUnlockerContract
{
    protected override IDocumentUnlocker Unlocker { get; } = new OpenDocumentUnlocker();
}
