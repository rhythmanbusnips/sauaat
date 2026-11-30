// free signals: https://194-242-56-10.sslip.io/m/gh
﻿using System.Runtime.Serialization;

namespace IniaAi.AiConnection.Enums;

public enum MessageSenderRole
{
    [EnumMember(Value = "user")]
    User,
    [EnumMember(Value = "assistant")]
    Assistant
}
