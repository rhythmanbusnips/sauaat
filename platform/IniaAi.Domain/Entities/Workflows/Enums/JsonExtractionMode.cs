// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using System.Runtime.Serialization;

namespace IniaAi.Domain.Entities.Workflows.Enums;

public enum JsonExtractionMode
{
    [EnumMember(Value = nameof(Single))]
    Single = 0,

    [EnumMember(Value = nameof(XmlTagPattern))]
    XmlTagPattern = 1,

    [EnumMember(Value = nameof(Regex))]
    Regex = 2,
}
