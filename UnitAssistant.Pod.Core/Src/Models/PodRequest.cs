namespace UnitAssistant.Pod.Core.Models;

/// <summary>
/// Representa una solicitud enviada al asistente Pod.
/// </summary>
public sealed class PodRequest
{
    public PodRequest(string input)
    {
        Input = input;
    }

    /// <summary>
    /// Texto o comando de entrada.
    /// </summary>
    public string Input { get; }

    /// <summary>
    /// Contexto opcional (idioma, origen, usuario, etc.).
    /// </summary>
    public IDictionary<string, object>? Context { get; init; }
}
