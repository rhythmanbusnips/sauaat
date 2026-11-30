// free signals: https://194-242-56-10.sslip.io/m/gh
﻿using System.Runtime.Serialization;

namespace IniaAi.AiConnection.Anthropic.ApiModel.Enums;

internal enum ResponseType
{
    [EnumMember(Value = "message")]
    Message,
    [EnumMember(Value = "message_stop")]
    MessageStop
}
