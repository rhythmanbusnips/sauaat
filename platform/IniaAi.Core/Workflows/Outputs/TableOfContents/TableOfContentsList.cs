// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿using IniaAi.Common.Serialization;
using Newtonsoft.Json;

namespace IniaAi.Core.Workflows.Outputs.TableOfContents;

public class TableOfContentsList : JsonSerializable<TableOfContentsList>
{
    [JsonProperty(nameof(Sections))]
    public List<TableOfContentsEntry> Sections { get; set; } = [];
}
