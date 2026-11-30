// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace IniaAi.Common.Interfaces.Services;

public sealed class RequestModelUse : IRequestModelUse
{
    private volatile bool _modelCalled;

    public bool ModelCalled => _modelCalled;

    public void MarkModelCalled()
    {
        _modelCalled = true;
    }
}
