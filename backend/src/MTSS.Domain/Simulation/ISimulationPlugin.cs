namespace MTSS.Domain.Simulation;

/// <summary>
/// Contrat versionne pour les plugins extensibles du moteur de simulation MTSS (V2+).
/// </summary>
public interface ISimulationPlugin
{
    string PluginId { get; }
    string ApiVersion { get; }
    void OnExerciseInit(Guid exerciseId, long randomSeed, string configJson);
    void OnTick(Guid exerciseId, DateTimeOffset simTime, TimeSpan deltaSim);
    void OnEvent(Guid exerciseId, string eventType, string payloadJson);
    void OnCommand(Guid exerciseId, string commandType, string payloadJson);
    string SerializeState(Guid exerciseId);
    void DeserializeState(Guid exerciseId, string stateJson);
}
