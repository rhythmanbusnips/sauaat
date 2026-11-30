// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace IniaAi.WebApi.Contracts.Responses.Diagnostics;

/// <summary>
/// The model call a model check made: the connector and model it reached, the tokens it used and how
/// long it took. Output tokens above zero show the model answered.
/// </summary>
public sealed record ModelCheckResponse(string Connector, string ModelId, int InputTokens, int OutputTokens, long DurationMilliseconds);
