using UnitAssistant.Pod.Core.Models;

namespace UnitAssistant.Pod.Core.Abstractions;

/// <summary>
/// Contrato principal del asistente Pod.
/// </summary>
public interface IPod
{
    /// <summary>
    /// Procesa una solicitud de forma asíncrona.
    /// </summary>
    Task<PodResponse> HandleAsync(
        PodRequest request,
        CancellationToken cancellationToken = default);
}
