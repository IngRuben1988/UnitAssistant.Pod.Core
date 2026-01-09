using UnitAssistant.Pod.Core.Abstractions;
using UnitAssistant.Pod.Core.Models;

namespace UnitAssistant.Pod.Core.Engine;

/// <summary>
/// Motor principal del asistente Pod.
/// </summary>
public sealed class PodEngine : IPod
{
    private readonly IReadOnlyCollection<IPodSkill> _skills;

    public PodEngine(IEnumerable<IPodSkill> skills)
    {
        _skills = skills.ToList().AsReadOnly();
    }

    public async Task<PodResponse> HandleAsync(
        PodRequest request,
        CancellationToken cancellationToken = default)
    {
        foreach (var skill in _skills)
        {
            if (!skill.CanHandle(request))
                continue;

            return await skill.ExecuteAsync(request, cancellationToken)
                              .ConfigureAwait(false);
        }

        return new PodResponse("No entiendo la solicitud.")
        {
            Handled = false
        };
    }
}
