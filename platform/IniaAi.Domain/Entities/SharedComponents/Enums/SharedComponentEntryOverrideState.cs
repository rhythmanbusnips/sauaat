// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using System.Runtime.Serialization;

namespace IniaAi.Domain.Entities.SharedComponents.Enums;

public enum SharedComponentEntryOverrideState
{
    [EnumMember(Value = nameof(None))]
    None = 1,

    [EnumMember(Value = nameof(Hidden))]
    Hidden = 2,

    [EnumMember(Value = nameof(BrokenOut))]
    BrokenOut = 3,
}
