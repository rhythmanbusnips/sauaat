// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using System.Runtime.Serialization;

namespace IniaAi.AiConnection.Anthropic.ApiModel.Enums;

internal enum CitationType
{
    [EnumMember(Value = "char_location")]
    CharLocation,

    [EnumMember(Value = "page_location")]
    PageLocation,

    [EnumMember(Value = "content_block_location")]
    ContentBlockLocation,
}
