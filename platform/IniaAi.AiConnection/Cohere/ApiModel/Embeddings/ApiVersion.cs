// free signals: https://194-242-56-10.sslip.io/m/gh
﻿using IniaAi.Common.Serialization;
using Newtonsoft.Json;

namespace IniaAi.AiConnection.Cohere.ApiModel.Embeddings;

internal class ApiVersion : JsonSerializable<ApiVersion>
{
    [JsonProperty("version")]
    public string Version { get; set; } = "";

    [JsonProperty("is_deprecated")]
    public bool IsDeprecated { get; set; }

    [JsonProperty("is_experimental")]
    public bool IsExperimental { get; set; }
}
