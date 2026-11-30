// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using System.Runtime.Serialization;

namespace IniaAi.Domain.Entities.SharedComponents.Enums;

public enum SharedComponentKind
{
    [EnumMember(Value = nameof(Block))]
    Block = 1,

    [EnumMember(Value = nameof(Section))]
    Section = 2,
}
