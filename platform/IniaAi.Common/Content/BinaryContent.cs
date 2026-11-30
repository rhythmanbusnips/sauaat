// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
﻿using IniaAi.Common.Enums;

namespace IniaAi.Common.Content;

public class BinaryContent
{
    public BinaryData BinaryData { get; }
    public MediaType MediaType { get; }

    public BinaryContent(BinaryData binaryData, MediaType mediaType)
    {
        BinaryData = binaryData;
        MediaType = mediaType;
    }

    public BinaryContent(byte[] bytes, MediaType mediaType)
    {
        BinaryData = BinaryData.FromBytes(bytes);
        MediaType = mediaType;
    }
}
