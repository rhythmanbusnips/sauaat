// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using System.Runtime.Serialization;

namespace IniaAi.Domain.Entities.SharedComponents.Enums;

public enum SharedComponentLinkState
{
    [EnumMember(Value = nameof(Linked))]
    Linked = 1,

    [EnumMember(Value = nameof(BrokenOut))]
    BrokenOut = 2,
}
