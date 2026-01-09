namespace UnitAssistant.Pod.Core.Models;

/// <summary>
/// Resultado procesado por el asistente Pod.
/// </summary>
public sealed class PodResponse
{
    public PodResponse(string? message)
    {
        Message = message;
    }

    /// <summary>
    /// Mensaje de salida del asistente.
    /// </summary>
    public string? Message { get; }

    /// <summary>
    /// Indica si la solicitud fue manejada.
    /// </summary>
    public bool Handled { get; init; } = true;
}
