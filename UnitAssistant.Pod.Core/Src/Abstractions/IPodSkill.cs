using UnitAssistant.Pod.Core.Models;

namespace UnitAssistant.Pod.Core.Abstractions;

/// <summary>
/// Define una habilidad que puede ejecutar el asistente Pod.
/// </summary>
public interface IPodSkill
{
    /// <summary>
    /// Determina si la habilidad puede manejar la solicitud.
    /// </summary>
    bool CanHandle(PodRequest request);

    /// <summary>
    /// Ejecuta la habilidad.
    /// </summary>
    Task<PodResponse> ExecuteAsync(
        PodRequest request,
        CancellationToken cancellationToken = default);
}
