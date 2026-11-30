// free signals: https://194-242-56-10.sslip.io/m/gh
namespace IniaAi.Core.Workflows.Annotations.Dates;

public readonly record struct DateReading(
    DateReadOutcome Outcome,
    NormalizedDate? Date);
