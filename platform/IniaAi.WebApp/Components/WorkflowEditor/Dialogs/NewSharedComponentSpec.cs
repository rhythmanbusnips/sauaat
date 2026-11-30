// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using IniaAi.WebApi.Contracts.Enums;

namespace IniaAi.WebApp.Components.WorkflowEditor.Dialogs;

public record NewSharedComponentSpec(SharedComponentKind Kind, string Name, string CategoryId, string? Description);
